namespace Universidad.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateModel : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Profesors", "Nombre", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Profesors", "Correo", c => c.String(nullable: false, maxLength: 150));
            AlterColumn("dbo.Profesors", "Telefono", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.Profesors", "Facultad", c => c.String(nullable: false, maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Profesors", "Facultad", c => c.String());
            AlterColumn("dbo.Profesors", "Telefono", c => c.String());
            AlterColumn("dbo.Profesors", "Correo", c => c.String());
            AlterColumn("dbo.Profesors", "Nombre", c => c.String());
        }
    }
}
