Imports GestionReclamosAPI.Data
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports System.Threading.Tasks

Namespace Controllers
    <ApiController>
    <Route("api/estados")>
    Public Class EstadosController
        Inherits ControllerBase
        Private ReadOnly _context As ReclamosDbcontext

        Public Sub New(context As ReclamosDbcontext)
            _context = context
        End Sub
        <HttpGet>
        Public Async Function ObtenerEstados() As Task(Of IActionResult)
            Dim estados = Await _context.Estados.ToListAsync()
            Return Ok(estados)
        End Function

        <HttpGet("{id}")>
        Public Async Function ObtenerEstado(id As Integer) As Task(Of IActionResult)
            Dim estado = Await _context.Estados.FirstOrDefaultAsync(Function(e) e.EstadoId = id)
            If estado Is Nothing Then
                Return NotFound(New With {.Message = "Estado no encontrado"})
            End If
            Return Ok(estado)
        End Function

    End Class
End Namespace