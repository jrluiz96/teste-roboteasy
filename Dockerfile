# Stage 1: Build do aplicativo Java com Maven e JDK 21
FROM eclipse-temurin:21-jdk-alpine AS builder
WORKDIR /app

# Copia os arquivos de configuração do Maven
COPY .mvn/ .mvn/
COPY mvnw pom.xml ./

# Torna o script mvnw executável
RUN chmod +x mvnw

# Baixa as dependências do Maven em cache
RUN ./mvnw dependency:go-offline -B

# Copia o código-fonte da aplicação
COPY src ./src

# Compila o projeto e gera o pacote .jar
RUN ./mvnw package -DskipTests -B

# Stage 2: Imagem final leve JRE 21 para execução
FROM eclipse-temurin:21-jre-alpine
WORKDIR /app

# Copia o arquivo .jar compilado do estágio anterior
COPY --from=builder /app/target/*.jar app.jar

# Expõe a porta do backend
EXPOSE 8080

# Executa a aplicação Spring Boot
ENTRYPOINT ["java", "-jar", "app.jar"]
