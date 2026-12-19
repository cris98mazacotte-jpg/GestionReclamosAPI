Imports GestionReclamosAPI.Data
Imports GestionReclamosAPI.Models
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports System
Imports System.Threading.Tasks

Namespace Controllers
    <ApiController>
    <Route("api/reclamos")>
    Public Class ReclamosController
        Inherits ControllerBase
        Private ReadOnly _context As ReclamosDbcontext

        Public Sub New(context As ReclamosDbcontext)
            _context = context
        End Sub
        <HttpPost>
        Public Async Function RegistrarReclamo(<FromBody> reclamo As Reclamo) As Task(Of IActionResult)
            If reclamo Is Nothing Then
                Return BadRequest(New With {.Message = "Debe enviar los datos del reclamo"})
            End If

            If String.IsNullOrWhiteSpace(reclamo.NombreSolicitante) OrElse
               String.IsNullOrWhiteSpace(reclamo.Documento) OrElse
               String.IsNullOrWhiteSpace(reclamo.Descripcion) OrElse
               String.IsNullOrWhiteSpace(reclamo.Asunto) Then
                Return BadRequest(New With {.Message = "Todos los campos son obligatorios"})
            End If

            Dim categoria = Await _context.Categorias.FirstOrDefaultAsync(Function(c) c.CategoriaId = reclamo.CategoriaId AndAlso c.Estado = True)

            If categoria Is Nothing Then
                Return BadRequest(New With {.Message = "La categoría no existe o está inactiva"})
            End If

            Dim estadoPendiente = Await _context.Estados.FirstOrDefaultAsync(Function(e) e.Descripcion.ToLower() = "pendiente")

            If estadoPendiente Is Nothing Then
                Return BadRequest(New With {.Message = "No existe el estado 'Pendiente'"})
            End If

            reclamo.ReclamoId = 0
            reclamo.NumeroReclamo = "REC-" & Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()
            reclamo.EstadoId = estadoPendiente.EstadoId
            reclamo.FechaRegistro = DateTime.UtcNow

            _context.Reclamos.Add(reclamo)
            Await _context.SaveChangesAsync()

            Return CreatedAtAction(
            NameOf(ObtenerReclamo),
            New With {.id = reclamo.ReclamoId},
            reclamo
        )

        End Function
        <HttpGet>
        Public Async Function ObtenerReclamos() As Task(Of IActionResult)
            Dim reclamos = Await _context.Reclamos.Include(Function(r) r.Categoria).Include(Function(r) r.Estado).ToListAsync()
            Return Ok(reclamos)
        End Function
        <HttpGet("{id}")>
        Public Async Function ObtenerReclamo(id As Integer) As Task(Of IActionResult)
            Dim reclamo = Await _context.Reclamos.Include(Function(r) r.Categoria).Include(Function(r) r.Estado).FirstOrDefaultAsync(Function(r) r.ReclamoId = id)
            If reclamo Is Nothing Then
                Return NotFound(New With {.Message = "Reclamo no encontrado"})
            End If
            Return Ok(reclamo)
        End Function
    End Class
End Namespace