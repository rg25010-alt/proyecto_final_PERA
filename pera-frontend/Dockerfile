FROM node:22-alpine AS build
WORKDIR /app

COPY pera-frontend/package.json pera-frontend/package-lock.json ./
RUN npm ci

COPY pera-frontend/ ./
RUN npm run build

FROM nginx:1.27-alpine AS final
COPY pera-frontend/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/pera-frontend/browser /usr/share/nginx/html
EXPOSE 80
