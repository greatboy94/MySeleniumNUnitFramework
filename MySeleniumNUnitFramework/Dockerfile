# Use the official .NET SDK image
FROM mcr.microsoft.com/dotnet/sdk:9.0

# Install or Update git
RUN apt-get update && apt-get install -y git

# Set the working directory
WORKDIR /app

# Clone the GitHub repository
RUN git clone https://YOUR_GITHUB_USERNAME:GITHUB_TOKEN@github.com/YOUR_GITHUB_USERNAME/YOUR_REPOSITORY.git .

# Copy test project files
COPY . .

# Restore dependencies
RUN dotnet restore

# Build the test project
RUN dotnet build --no-restore

# Run the tests
CMD ["dotnet", "test"]