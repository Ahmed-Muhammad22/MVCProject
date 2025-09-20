using Demo.DataAccess.Models.DepartmentModule;

namespace Demo.DataAccess.Data.Configurations
{
    //V4!
    internal class DepartmentConfigurations : BaseEntityConfigurations<Department>, IEntityTypeConfiguration<Department>
    {
        public new void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(D => D.Id).UseIdentityColumn(10,10);
            builder.Property(D => D.Name).HasColumnType("varchar(20)");
            builder.Property(D => D.Code).HasColumnType("varchar(20)");
            //builder.Property(D => D.CreatedOn).HasDefaultValueSql("GETDATE()"); // modifiable
            //builder.Property(D => D.ModifiedOn).HasComputedColumnSql("GETDATE()");// not modifiable
             base.Configure(builder);
        }
    }
}
