PASOS PARA ACTUALIZAR LA BASE DE DATOS Y PROBAR USUARIO

1. Abra la solución Universidad.slnx en Visual Studio.
2. Espere a que restauren los paquetes NuGet.
3. Vaya a Tools > NuGet Package Manager > Package Manager Console.
4. Ejecute este comando:

   Update-Database

5. Ejecute el proyecto.
6. En el menú aparecerá la opción Usuarios.

NOTAS
- Se agregó la entidad Usuario siguiendo el mismo formato del proyecto.
- El password se guarda con hash SHA256, no en texto plano.
- El listado oculta el password con ********.
- La semilla carga datos para Curso, Profesor y Usuario.
