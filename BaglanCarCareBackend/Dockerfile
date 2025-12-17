# Geliştirme için SDK imajını kullanıyoruz
FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /app

# Dosyaları kopyalama işini docker-compose'daki "volumes" yapacak.
# Bu yüzden burası sade kalabilir.
EXPOSE 8080

# Konteyner başladığında projeyi geliştirme modunda (hot reload) başlat
ENTRYPOINT ["dotnet", "watch", "run", "--project", "BaglanCarCare.WebApi/BaglanCarCare.WebApi.csproj", "--urls", "http://*:8080"]