@echo off
echo Starting RabbitMQ test for machine communication...
echo.

REM Make sure RabbitMQ is installed and running
echo Make sure RabbitMQ Server is running on your machine!
echo If not, download and install from https://www.rabbitmq.com/download.html
echo.
pause

REM Run the C# RabbitMQ demo
echo Starting C# RabbitMQ service...
start dotnet run --project src/Infrastructure/NexusCore.Infrastructure/NexusCore.Infrastructure.csproj

REM Wait a bit to ensure C# service is up
echo Waiting for C# service to start...
timeout /t 5

REM If Go is installed, run the machine client
WHERE go >nul 2>nul
IF %ERRORLEVEL% EQU 0 (
    echo Installing required Go packages...
    go get github.com/rabbitmq/amqp091-go

    echo Starting Golang machine client...
    start go run machine-client.go
) ELSE (
    echo Go is not installed. Please install Go from https://go.dev/dl/ to run the machine client.
    echo Then run: go get github.com/rabbitmq/amqp091-go
    echo And then: go run machine-client.go
)

echo.
echo Test setup complete!
echo The C# service and Golang machine client (if Go is installed) should now be running and communicating.
echo Check the console windows for messages being exchanged.
echo.
echo Press any key to terminate the test...
pause
