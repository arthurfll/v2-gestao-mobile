# Ambiente de compilacao do APK: .NET 11 + workload maui-android + JDK + Android SDK. Ver README.md.
FROM mcr.microsoft.com/dotnet/sdk:11.0

# Mesma versao do workload da maquina de desenvolvimento (dotnet workload list).
ARG WORKLOAD_VERSION=11.0.100.1

# USER: o instalador do Android SDK falha sem ele, e o build do Docker nao o define.
ENV USER=root \
    JAVA_HOME=/opt/jdk \
    ANDROID_HOME=/opt/android-sdk \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1

RUN apt-get update \
    && apt-get install -y --no-install-recommends openjdk-21-jdk-headless unzip libfontconfig1 \
    && ln -s "$(dirname "$(dirname "$(readlink -f "$(command -v javac)")")")" "$JAVA_HOME" \
    && rm -rf /var/lib/apt/lists/*

RUN dotnet workload install maui-android --version "$WORKLOAD_VERSION"

# O proprio workload sabe quais pecas do Android SDK (plataforma, build-tools) ele exige: um projeto vazio basta
# para baixa-las. AcceptAndroidSDKLicenses aceita as licencas do Android SDK, como ja faz a CI.
RUN dotnet new android -o /tmp/sonda \
    && dotnet build /tmp/sonda -t:InstallAndroidDependencies \
        -p:AndroidSdkDirectory="$ANDROID_HOME" \
        -p:JavaSdkDirectory="$JAVA_HOME" \
        -p:AcceptAndroidSDKLicenses=true \
    && rm -rf /tmp/sonda

WORKDIR /work
