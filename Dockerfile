FROM maven:3.9.9-eclipse-temurin-21-alpine AS build
WORKDIR /build
COPY CoTyPhuWeb/MayChuJava/pom.xml .
RUN mvn -B -q dependency:go-offline
COPY CoTyPhuWeb/MayChuJava/src ./src
RUN mvn -B -DskipTests package

FROM eclipse-temurin:21-jre-alpine
WORKDIR /app
COPY --from=build /build/target/cotyphu-web-*.jar /app/app.jar
COPY CoTyPhuWeb/PhiaNguoiChoi /app/PhiaNguoiChoi
ENV COTYPHU_FRONTEND_DIR=/app/PhiaNguoiChoi
ENV SSL_ENABLED=false
ENV PORT=8080
EXPOSE 8080 8443
ENTRYPOINT ["java", "-XX:+UseSerialGC", "-Xms64m", "-Xmx320m", "-jar", "/app/app.jar"]
