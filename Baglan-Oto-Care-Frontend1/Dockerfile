# Node.js imajı
FROM node:20-alpine

WORKDIR /app

# Paket listesini kopyala ve yükle
COPY package*.json ./
RUN npm install

# Kaynak kodları yine docker-compose "volumes" ile bağlayacağız.
EXPOSE 5173

# Vite sunucusunu başlat
CMD ["npm", "run", "dev", "--", "--host"]