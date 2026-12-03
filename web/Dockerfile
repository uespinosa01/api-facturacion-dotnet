# Compilación
FROM node:22-alpine AS compilacion
WORKDIR /web
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build

# Servidor: archivos estáticos y /api redirigido a la API
FROM nginx:1.27-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=compilacion /web/dist /usr/share/nginx/html
EXPOSE 80
