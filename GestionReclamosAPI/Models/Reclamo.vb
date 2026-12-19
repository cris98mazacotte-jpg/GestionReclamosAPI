Namespace Models
    Public Class Reclamo
        Public Property ReclamoId As Integer
        Public Property NumeroReclamo As String
        Public Property NombreSolicitante As String
        Public Property Documento As String
        Public Property Asunto As String
        Public Property CategoriaId As Integer
        Public Property Descripcion As String
        Public Property EstadoId As Integer
        Public Property FechaRegistro As DateTime

        Public Property Categoria As CategoriaReclamo
        Public Property Estado As EstadoReclamo


    End Class
End Namespace
