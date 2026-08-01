
docker compose up --build

Проверка работы

# 1. Создать операцию
curl -X POST http://localhost:8080/operations -H "Content-Type: application/json" -d '{"operationId":"test-1","amount":"100.00","currency":"RUB","description":"Test"}'

# 2. Отправить на оплату
curl -X POST http://localhost:8080/operations/test-1/submit

# 3. Проверить статус (через 5-10 секунд)
curl http://localhost:8080/operations/test-1

Ожидаемый результат: "status": "COMPLETED"

Логи -  docker compose logs candidate-service