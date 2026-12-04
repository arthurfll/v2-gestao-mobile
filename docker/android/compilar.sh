#!/usr/bin/env bash
# Gera o APK dentro do container (compose.yaml). Variaveis: CONFIGURACAO (Debug|Release) e API_URL.
set -euo pipefail

configuracao="${CONFIGURACAO:-Debug}"
api="${API_URL:-}"

case "$configuracao" in
  Debug) ;;
  Release)
    if [[ "$api" != https://* ]]; then
      echo "Release exige API_URL com https://" >&2
      exit 1
    fi
    ;;
  *)
    echo "CONFIGURACAO deve ser Debug ou Release (veio '$configuracao')" >&2
    exit 1
    ;;
esac

# Compila uma copia: bin/ e obj/ da maquina tem caminhos do Windows e nao podem ser misturados com os do Linux.
# ApiLocal.props fica de fora para o endereco da API vir somente de API_URL.
mkdir -p /work
tar -C /src \
  --exclude=bin --exclude=obj --exclude=./artifacts --exclude=./.git \
  --exclude=ApiLocal.props --exclude=.env \
  -cf - . | tar -C /work -xf -
cd /work

# EmbedAssembliesIntoApk: sem isso o APK de Debug so funciona instalado pelo proprio build (fast deployment).
dotnet publish src/Alicerce.Gestao.App/Alicerce.Gestao.App.csproj \
  -f net11.0-android \
  -c "$configuracao" \
  -p:AndroidSdkDirectory="$ANDROID_HOME" \
  -p:JavaSdkDirectory="$JAVA_HOME" \
  -p:AndroidPackageFormats=apk \
  -p:EmbedAssembliesIntoApk=true \
  -p:ApiUrl="$api"

if [[ -z "$api" ]]; then
  modo=simulado
else
  modo=api
fi

origem="$(find src/Alicerce.Gestao.App/bin/"$configuracao"/net11.0-android -name '*-Signed.apk' -path '*publish*' | head -n 1)"
if [[ -z "$origem" ]]; then
  echo "O build terminou sem gerar o APK assinado." >&2
  exit 1
fi

destino="/saida/alicerce-gestao-${configuracao,,}-${modo}.apk"
cp "$origem" "$destino"
echo
echo "APK: artifacts/apk/$(basename "$destino") ($(du -h "$destino" | cut -f1))"
