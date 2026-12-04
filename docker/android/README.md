# Gerar o APK em container

O container tem o .NET 11 SDK, o workload `maui-android`, o OpenJDK 21 e o Android SDK. Nada disso precisa
ser instalado na máquina, só o Docker Desktop. Construir a imagem aceita as licenças do Android SDK.

## Comandos (PowerShell, na raiz do repositório)

```powershell
docker compose build                 # primeira vez, e quando o Dockerfile mudar
docker compose run --rm apk          # APK de Debug em modo simulado (dados fictícios)
```

O APK sai em `artifacts/apk/` (fora do git). O container termina sozinho depois do build.

| Preciso de… | Variáveis |
|---|---|
| Testar telas sem API | nenhuma |
| Celular por USB com a API local | `API_URL=http://localhost:8080` e `adb reverse tcp:8080 tcp:8080` |
| Emulador com a API local | `API_URL=http://10.0.2.2:8080` |
| APK de Release | `CONFIGURACAO=Release` e `API_URL=https://...` |

Com `API_URL`, o app sai **somente leitura** (`docs/adr/0008`).

```powershell
docker compose run --rm -e API_URL=http://localhost:8080 apk
docker compose run --rm -e CONFIGURACAO=Release -e API_URL=https://gestao.construtoraalicerce.cloud apk
```

- Debug aceita HTTP somente para `localhost`, `127.0.0.1` e `10.0.2.2`. Debug apontado para fora da máquina
  de desenvolvimento é somente leitura (`docs/adr/0005`).
- O `ApiLocal.props` da máquina é ignorado: o endereço vem só de `API_URL`.

## Instalar no aparelho

Copie o `.apk` para o celular e abra (o Android pede para permitir a instalação dessa fonte), ou, com a
depuração USB ligada e o `adb` na máquina: `adb install -r artifacts/apk/<arquivo>.apk`.

## Assinatura

Os APKs saem assinados com uma **chave de teste**, guardada no volume `chave-de-teste`. Serve para testar;
não serve para distribuir. Apagar o volume (`docker compose down -v`) gera outra chave, e o aparelho passa a
exigir desinstalar o app antes de instalar o novo. A chave definitiva e a forma de distribuição estão em
aberto (`docs/adr/0004`).

## O que o container não faz

Não roda o app: não há emulador. Compilar não prova que a tela funciona no Android
(`docs/android-pendencias.md`).

## Publicar na página "Aplicativo" do site

1. Aumente `ApplicationVersion` e `ApplicationDisplayVersion` no `.csproj` do App.
2. Gere o Release com a API de produção.
3. Copie para `../v2-alicerce/frontend/public/baixar/alicerce-gestao.apk` e atualize `VERSAO` em
   `frontend/src/paginas/Aplicativo.tsx`.

O QR code (`baixar/qrcode.svg`) aponta para o endereço fixo do arquivo e não muda entre versões. A publicação
acontece no push da `master` do `v2-alicerce`.
