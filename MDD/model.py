from pathlib import Path
import re

folder = Path(__file__).parent
lines = (folder / "model.txt").read_text(encoding="utf-8-sig").splitlines()
code = ["namespace Dice;", "", "public partial class " + lines[0], "{"]
for field in lines[1:]:
    code.append("    public " + field + " { get; private set; }")
code.append("}")
(folder / "Player.cs").write_text("\n".join(code) + "\n", encoding="utf-8")

uml = ["@startuml"]
for file in ["Player.cs", "Program.cs"]:
    for line in (folder / file).read_text(encoding="utf-8-sig").splitlines():
        match = re.match(r"public (?:partial )?class (\w+)", line)
        if match:
            name = match[1]
            if "class " + name not in uml:
                uml.append("class " + name)
        elif line.startswith("    public ") and "static" not in line:
            uml.append(name + " : +" + line[11:].split(" {")[0])
uml.extend(['Game "1" o-- "0..*" Player', '@enduml'])
(folder / "Dice.puml").write_text("\n".join(uml), encoding="utf-8")
