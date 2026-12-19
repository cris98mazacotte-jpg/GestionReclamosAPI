Imports Microsoft.AspNetCore.Builder
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Configuration
Imports GestionReclamosAPI.Data

Module Program
    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)
        builder.Services.AddControllers()
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        Dim cadenaConexion As String =
            builder.Configuration.GetConnectionString("DefaultConnection")

        builder.Services.AddDbContext(Of ReclamosDbcontext)(
        Sub(options As DbContextOptionsBuilder)
            options.UseSqlServer(cadenaConexion)
        End Sub
        )

        Dim app = builder.Build()

        If app.Environment.IsDevelopment() Then
            app.UseDeveloperExceptionPage()
            app.UseSwagger()
            app.UseSwaggerUI()
    End If

    app.useHttpsRedirection()
    app.UseAuthorization()

    app.mapControllers()

    app.Run()
    End Sub
End Module