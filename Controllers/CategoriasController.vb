Imports GestionReclamosAPI.Data
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports System.Threading.Tasks
Namespace Controllers
    <ApiController>
    <Route("api/categorias")>
    Public Class CategoriasController
        Inherits ControllerBase
        Private ReadOnly _context As ReclamosDbcontext
        Public Sub New(context As ReclamosDbcontext)
            _context = context
        End Sub

        <HttpGet>
        Public Async Function ObtenerCategorias() As Task(Of IActionResult)
            Dim categorias = Await _context.Categorias.Where(Function(c) c.Estado = True).ToListAsync()
            Return Ok(categorias)
        End Function

        <HttpGet("{id}")>
        Public Async Function ObtenerCategoria(id As Integer) As Task(Of IActionResult)
            Dim categoria = Await _context.Categorias.FirstOrDefaultAsync(Function(c) c.CategoriaId = id)
            If categoria Is Nothing Then
                Return NotFound(New With {.Message = "Categoría no encontrada"})
            End If
            Return Ok(categoria)
        End Function

    End Class
End Namespace
