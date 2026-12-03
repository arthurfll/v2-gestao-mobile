# 0003 — Plataformas e versões mínimas

Situação: aceita (03/12/2026).

## Decisão
- Alvos: `net11.0-android` (mínimo API 24) e `net11.0-windows10.0.19041.0` (só desenvolvimento e teste).
- iOS adiado: sem alvo `net11.0-ios` e sem `Platforms/iOS` até o responsável pedir.
- Windows sem empacotamento (`WindowsPackageType=None`).

## Origem
Pedido do responsável (03/12/2026). Os mínimos de Android (24) e iOS (15, para quando voltar) são os do
modelo `maui` do SDK 11.0.100 instalado.
