Imports GestionReclamosAPI.Models
Imports Microsoft.EntityFrameworkCore

Namespace Data

    Public Class ReclamosDbcontext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of ReclamosDbcontext))
            MyBase.New(options)
        End Sub

        Public Property Categorias As DbSet(Of CategoriaReclamo)
        Public Property Estados As DbSet(Of EstadoReclamo)

        Public Property Reclamos As DbSet(Of Reclamo)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            modelBuilder.Entity(Of CategoriaReclamo)(
              Sub(entity)
                  entity.ToTable("CategoriaReclamos")
                  entity.HasKey(Function(c) c.CategoriaId)
              End Sub)

            modelBuilder.Entity(Of EstadoReclamo)(
              Sub(entity)
                  entity.ToTable("EstadoRelamos")
                  entity.HasKey(Function(c) c.EstadoId)
              End Sub)

            modelBuilder.Entity(Of Reclamo)(
              Sub(entity)
                  entity.ToTable("Reclamos")
                  entity.HasKey(Function(c) c.ReclamoId)
                  entity.HasIndex(Function(c) c.NumeroReclamo).IsUnique()
                  entity.HasOne(Function(c) c.Categoria).WithMany().HasForeignKey(Function(c) c.CategoriaId)
                  entity.HasOne(Function(c) c.Estado).WithMany().HasForeignKey(Function(c) c.EstadoId)
              End Sub)

        End Sub

    End Class

End Namespace
