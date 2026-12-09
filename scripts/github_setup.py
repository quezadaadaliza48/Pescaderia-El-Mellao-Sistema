#!/usr/bin/env python3
"""Crea el repositorio privado en GitHub, etiquetas, colaboradores, issues (épicas + HU)
y el GitHub Project (tablero SCRUM) a partir de docs/historias.json.

Requisitos: git, GitHub CLI (gh) autenticado:  gh auth login
            y permiso de proyectos:            gh auth refresh -s project

Uso:
  python scripts/github_setup.py --colaboradores usuario1,usuario2,usuario3
  python scripts/github_setup.py --dry-run          # solo muestra lo que haría
"""
import argparse
import json
import shlex
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DATA = json.loads((ROOT / "docs" / "historias.json").read_text(encoding="utf-8"))


class Gh:
    def __init__(self, dry):
        self.dry = dry
        self.n = 0

    def run(self, *args, stdin=None, fake=""):
        if self.dry:
            print("[dry-run]", " ".join(shlex.quote(a) for a in args))
            return fake
        r = subprocess.run(args, input=stdin, capture_output=True, text=True, encoding="utf-8")
        if r.returncode != 0:
            print(f"ERROR: {' '.join(args)}\n{r.stderr}", file=sys.stderr)
            raise SystemExit(r.returncode)
        return r.stdout.strip()

    def ok(self, *args, stdin=None):
        """Ejecuta sin abortar si falla (p. ej. recurso que ya existe)."""
        if self.dry:
            print("[dry-run]", " ".join(shlex.quote(a) for a in args))
            return True
        r = subprocess.run(args, input=stdin, capture_output=True, text=True, encoding="utf-8")
        if r.returncode != 0:
            print(f"  (omitido) {' '.join(args[:5])}… {r.stderr.strip()[:120]}")
        return r.returncode == 0


def cuerpo_hu(h):
    L = [f"**Como** {h['como']}, **quiero** {h['quiero']}, **para** {h['para']}.", ""]
    L.append(
        f"**Épica:** {h['epica']} · **Módulo:** {h['modulo']} · **Valor:** {h['valorNegocio']} · "
        f"**Estimación:** {h['estimacion']} pts · **Prioridad:** {h['prioridad']}"
    )
    L.append(f"**Origen:** {h['origen']}")
    deps = ", ".join(h["dependencias"]) or "Ninguna"
    L.append(f"**Dependencias:** {deps}\n")
    if h.get("tareas"):
        L.append("### Tareas")
        L += [f"- [ ] {t if isinstance(t, str) else t.get('titulo', t)}" for t in h["tareas"]]
        L.append("")
    L.append("### Criterios de aceptación (Gherkin)")
    for i, e in enumerate(h["escenarios"], 1):
        L.append(f"\n**Escenario {i} – {e['titulo']}**")
        L.append(f"- **Dado que** {e['dado']}")
        L.append(f"- **Cuando** {e['cuando']}")
        L.append(f"- **Entonces** {e['entonces']}")
    if h.get("reglas"):
        L.append("\n### Reglas de negocio y requerimientos no funcionales")
        L += [f"- {r}" for r in h["reglas"]]
    L.append("\n### Definición de Terminado")
    L += [f"- [ ] {d}" for d in DATA["dod"]]
    return "\n".join(L)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--owner", help="Usuario u organización dueña (por defecto, el usuario de gh)")
    ap.add_argument("--repo", default=DATA["proyecto"]["repo"])
    ap.add_argument("--colaboradores", default="", help="Usuarios de GitHub separados por coma")
    ap.add_argument("--dry-run", action="store_true")
    a = ap.parse_args()

    gh = Gh(a.dry_run)
    owner = a.owner or gh.run("gh", "api", "user", "-q", ".login", fake="OWNER")
    full = f"{owner}/{a.repo}"
    print(f"== Repositorio: {full}")

    # 1) Git local + repo remoto privado
    if not (ROOT / ".git").exists():
        gh.run("git", "-C", str(ROOT), "init", "-b", "main")
        gh.run("git", "-C", str(ROOT), "add", "-A")
        gh.run("git", "-C", str(ROOT), "commit", "-m",
               "chore: estructura inicial con Arquitectura Limpia (HU-00)")
    gh.ok("gh", "repo", "create", full, "--private", "--source", str(ROOT), "--remote", "origin", "--push",
          "--description", DATA["proyecto"]["descripcion"])

    # 2) Etiquetas
    print("== Etiquetas")
    for l in DATA["labels"]:
        gh.ok("gh", "label", "create", l["name"], "--repo", full, "--color", l["color"],
              "--description", l["description"], "--force")

    # 3) Colaboradores (profesor + integrantes). La API exige usuario de GitHub, no correo.
    print("== Colaboradores")
    usuarios = [u.strip() for u in a.colaboradores.split(",") if u.strip()] + [DATA["proyecto"]["profesor"]]
    for u in dict.fromkeys(usuarios):
        gh.ok("gh", "api", "-X", "PUT", f"repos/{full}/collaborators/{u}", "-f", "permission=push")

    # 4) Proyecto SCRUM
    print("== GitHub Project")
    proj = json.loads(gh.run("gh", "project", "create", "--owner", owner, "--title", DATA["proyecto"]["titulo"],
                             "--format", "json", fake='{"number": 1, "id": "PVT_fake"}'))
    num, pid = str(proj["number"]), proj["id"]
    gh.ok("gh", "project", "link", num, "--owner", owner, "--repo", full)
    gh.ok("gh", "project", "field-create", num, "--owner", owner, "--name", "Estimate", "--data-type", "NUMBER")
    gh.ok("gh", "project", "field-create", num, "--owner", owner, "--name", "Priority",
          "--data-type", "SINGLE_SELECT", "--single-select-options", ",".join(DATA["prioridades"]))
    gh.ok("gh", "project", "field-create", num, "--owner", owner, "--name", "Estado",
          "--data-type", "SINGLE_SELECT", "--single-select-options", ",".join(DATA["estados"]))
    fields = {}
    if not a.dry_run:
        raw = json.loads(gh.run("gh", "project", "field-list", num, "--owner", owner, "--format", "json"))
        fields = {f["name"]: f for f in raw["fields"]}
    def asignar(item_id, campo, valor):
        f = fields.get(campo)
        if not f or a.dry_run:
            return
        base = ["gh", "project", "item-edit", "--id", item_id, "--project-id", pid, "--field-id", f["id"]]
        if campo == "Estimate":
            gh.ok(*base, "--number", str(valor))
        else:
            op = next((o["id"] for o in f.get("options", []) if o["name"] == valor), None)
            if op:
                gh.ok(*base, "--single-select-option-id", op)

    def crear_issue(titulo, cuerpo, labels):
        gh.n += 1
        args = ["gh", "issue", "create", "--repo", full, "--title", titulo, "--body-file", "-"]
        for l in labels:
            args += ["--label", l]
        return gh.run(*args, stdin=cuerpo, fake=f"https://github.com/{full}/issues/{gh.n}")

    def al_tablero(url):
        out = gh.run("gh", "project", "item-add", num, "--owner", owner, "--url", url, "--format", "json",
                     fake='{"id": "PVTI_fake"}')
        return json.loads(out)["id"]

    # 5) Épicas
    print("== Épicas")
    for e in DATA["epicas"]:
        url = crear_issue(f"{e['id']} · {e['titulo']}", e["descripcion"], ["epic", e["label"]])
        item = al_tablero(url)
        asignar(item, "Estado", "Epics")

    # 6) Historias (en orden de prioridad)
    print("== Historias de usuario")
    for h in sorted(DATA["historias"], key=lambda x: x.get("orden", 999)):
        url = crear_issue(f"{h['id']} · {h['titulo']}", cuerpo_hu(h), ["historia-de-usuario", *h["labels"]])
        item = al_tablero(url)
        asignar(item, "Estimate", h["estimacion"])
        asignar(item, "Priority", h["prioridad"])
        asignar(item, "Estado", h["estado"])

    print("\nListo. Pendiente manual: invitar por correo a quien aún no tenga usuario "
          "y agregar a todos al Project (Settings > Manage access). Ver README.")


if __name__ == "__main__":
    main()
