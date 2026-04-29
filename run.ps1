docker-compose up -d --build

Start-Sleep -Seconds 10

Invoke-RestMethod -Method Put -Uri "http://localhost:8080/admin/databases?name=FileDropDB" -ContentType "application/json" -Body '{"Settings":{},"Disabled":false}'