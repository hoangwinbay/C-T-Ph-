@ECHO OFF
SETLOCAL
SET "MAVEN_DIST_URL=https://repo.maven.apache.org/maven2/org/apache/maven/apache-maven/3.9.9/apache-maven-3.9.9-bin.zip"
SET "WRAPPER_BASE=%USERPROFILE%\.m2\wrapper\dists\apache-maven-3.9.9"
SET "MVN_CMD=%WRAPPER_BASE%\apache-maven-3.9.9\bin\mvn.cmd"

IF NOT EXIST "%MVN_CMD%" (
    ECHO Dang tai Apache Maven 3.9.9 cho du an MayChuJava...
    powershell -NoProfile -ExecutionPolicy Bypass -Command ^
      "$ErrorActionPreference='Stop'; New-Item -ItemType Directory -Force -Path '%WRAPPER_BASE%' | Out-Null; $zip='%WRAPPER_BASE%\maven.zip'; Invoke-WebRequest -Uri '%MAVEN_DIST_URL%' -OutFile $zip; Expand-Archive -Path $zip -DestinationPath '%WRAPPER_BASE%' -Force; Remove-Item $zip -Force"
    IF ERRORLEVEL 1 EXIT /B 1
)

CALL "%MVN_CMD%" %*
EXIT /B %ERRORLEVEL%
