#!/usr/bin/env bash
# Uso: empaquetar.sh <version>  -> deja en artefacto/ zip (win), tar.gz, deb y rpm (linux) y el zip del sitio web.
set -euo pipefail
v="$1"; out=artefacto; mkdir -p "$out"
proj=SorteoEvento/SorteoEvento.csproj
for rid in win-x64 linux-x64; do
  dotnet publish "$proj" -c Release -r "$rid" --self-contained -p:Version="$v" -p:DebugType=None -o "pub/$rid"
done
# Sitio web (Blazor WASM, estatico). El zip no lleva los .br/.gz: IIS sirve los archivos tal cual.
dotnet publish SorteoEvento.Web/SorteoEvento.Web.csproj -c Release -p:Version="$v" -o pub/web
(cd pub/web/wwwroot && zip -qr "../../../$out/SorteoEvento-Web-$v.zip" . -x "*.br" "*.gz")
(cd pub/win-x64 && zip -qr "../../$out/SorteoEvento-$v-win-x64.zip" .)
tar -C pub/linux-x64 -czf "$out/SorteoEvento-$v-linux-x64.tar.gz" .

# deb/rpm con nfpm. deb/rpm usan "~" para pre-release (0.1.0~rc.1 < 0.1.0).
pv="${v/-/\~}"
curl -fsSL https://github.com/goreleaser/nfpm/releases/download/v2.49.1/nfpm_2.49.1_Linux_x86_64.tar.gz | tar -xz nfpm
chmod +x pub/linux-x64/SorteoEvento
cat > pub/sorteoevento.desktop <<DESK
[Desktop Entry]
Type=Application
Name=Sorteo Evento
Exec=/usr/bin/sorteoevento
Icon=sorteoevento
Terminal=false
Categories=Utility;
DESK
cat > pub/nfpm.yaml <<YML
name: sorteoevento
arch: amd64
version: "$pv"
maintainer: Escorial SAIC
description: Sorteo de premios para eventos
license: Proprietary
contents:
  - src: pub/linux-x64/
    dst: /opt/sorteoevento/
    type: tree
  - src: /opt/sorteoevento/SorteoEvento
    dst: /usr/bin/sorteoevento
    type: symlink
  - src: pub/sorteoevento.desktop
    dst: /usr/share/applications/sorteoevento.desktop
  - src: SorteoEvento/Resources/icono.png
    dst: /usr/share/icons/hicolor/256x256/apps/sorteoevento.png
YML
for f in deb rpm; do ./nfpm package -f pub/nfpm.yaml -p $f -t "$out/"; done
rm -rf pub nfpm
