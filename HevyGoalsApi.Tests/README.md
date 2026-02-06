# HevyGoalsApi Tests

This project contains comprehensive tests for the HevyGoals API using xUnit.

## Test Structure

### Unit Tests
- **ModelTests.cs** - Tests for all model classes (Goal, User, UserSettings, etc.)
  - Tests model creation and validation
  - Tests ID generation
  - Tests default values
  - No database required ✅

### Integration Tests
- **GoalsEndpointsTests.cs** - Tests for /goals endpoints
  - GET /goals
  - GET /goals/{id}
  - POST /goals
  - PUT /goals/{id}
  - DELETE /goals/{id}
  
- **UserSettingsEndpointsTests.cs** - Tests for user and settings endpoints
  - GET /users/{id}
  - GET /users/{userId}/settings
  - PUT /users/{userId}/settings
  - PATCH /users/{userId}/settings/ui-preferences

## Requirements

### For Unit Tests (ModelTests)
- No additional requirements
- Run: `dotnet test --filter "FullyQualifiedName~ModelTests"`

### For Integration Tests
- **MongoDB must be running locally**
  - Default connection: `mongodb://localhost:27017`
  - Test database: `HevyGoalsTestDb` (automatically created and cleaned)

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Only Model Tests (No MongoDB Required)
```bash
dotnet test --filter "FullyQualifiedName~ModelTests"
```

### Run Only Integration Tests
```bash
dotnet test --filter "FullyQualifiedName~EndpointsTests"
```

### Run with Verbose Output
```bash
dotnet test --verbosity normal
```

### Run with Code Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Test Dependencies

- **xUnit** - Test framework
- **FluentAssertions** - Fluent assertion library for readable test assertions
- **Moq** - Mocking library (ready for future use)
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing support with WebApplicationFactory

## Test Database

Integration tests use a separate MongoDB database (`HevyGoalsTestDb`) that is:
- Automatically dropped and recreated before each test run
- Isolated from the development/production databases
- Never affects your actual data

## Writing New Tests

### Unit Test Example
```csharp
[Fact]
public void Model_Property_BehavesCorrectly()
{
    // Arrange
    var model = new Model();
    
    // Act
    model.Property = "value";
    
    // Assert
    model.Property.Should().Be("value");
}
```

### Integration Test Example
```csharp
[Fact]
public async Task Endpoint_ReturnsExpectedResult()
{
    // Arrange
    var newItem = new Item { Name = "Test" };
    
    // Act
    var response = await _client.PostAsJsonAsync("/items", newItem);
    
    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Created);
}
```

## Troubleshooting

### "MongoDB connection failed"
Ensure MongoDB is running:
```bash
# Check if MongoDB is running
mongosh --eval "db.version()"

# Start MongoDB (Windows)
net start MongoDB

# Start MongoDB (macOS/Linux with Homebrew)
brew services start mongodb-community
```

### "Multiple database providers registered"
This error occurs if you try to mix MongoDB and InMemory providers. The test factory is configured to use MongoDB only.

## CI/CD Integration

For CI/CD pipelines, you can:
1. Run only model tests (no MongoDB required)
2. Use MongoDB in a container for integration tests
3. Skip integration tests if MongoDB is unavailable

Example GitHub Actions configuration:
```yaml
- name: Run Unit Tests
  run: dotnet test --filter "FullyQualifiedName~ModelTests"

- name: Start MongoDB
  uses: supercharge/mongodb-github-action@1.10.0
  
- name: Run Integration Tests
  run: dotnet test --filter "FullyQualifiedName~EndpointsTests"
```
