docker-compose up -d --build

sleep 10

curl -X PUT "http://localhost:8080/admin/databases?name=FileDropDB" -d '{"Settings":{},"Disabled":false}'