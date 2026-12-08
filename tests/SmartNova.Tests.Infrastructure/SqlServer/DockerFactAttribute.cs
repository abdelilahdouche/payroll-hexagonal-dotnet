namespace SmartNova.Tests.Infrastructure.SqlServer;

/// <summary>A test that needs a Docker engine (Testcontainers starts a real SQL Server).</summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class DockerFactAttribute : FactAttribute
{
    public DockerFactAttribute()
    {
        if (!IsAvailable)
            Skip = "Docker is not available: start Docker Desktop (or set DOCKER_HOST) to run the SQL Server tests.";
    }

    public static bool IsAvailable { get; } =
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DOCKER_HOST"))
        || File.Exists("/var/run/docker.sock")
        || (OperatingSystem.IsWindows() && File.Exists("\\\\.\\pipe\\docker_engine"));
}
