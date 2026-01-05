# --- Estágio 1: Build (Node.js) ---
FROM node:20-alpine AS build
WORKDIR /app

# Copia apenas o package.json primeiro para aproveitar o cache do Docker
COPY package*.json ./
RUN npm ci

# Copia o resto do código e faz o build
COPY . .
RUN npm run build

# --- Estágio 2: Servidor (Nginx) ---
FROM nginx:alpine

# Remove a config padrão do Nginx
RUN rm /etc/nginx/conf.d/default.conf

# Copia a config personalizada
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Copia os arquivos gerados pelo build do Angular
COPY --from=build /app/dist/frontend/browser /usr/share/nginx/html

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]