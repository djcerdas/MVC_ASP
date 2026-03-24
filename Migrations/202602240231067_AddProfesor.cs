namespace Universidad.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProfesor : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Profesors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 120),
                        FechaIngreso = c.DateTime(nullable: false),
                        Correo = c.String(nullable: false, maxLength: 200),
                        Telefono = c.String(maxLength: 30),
                        Facultad = c.String(nullable: false, maxLength: 60),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Profesors");
        }
    }
}
