using ApiPedidos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiPedidos.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // CONFIGURAÇÃO: PRODUTO
            // =========================
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(p => p.Nome)
                    .IsRequired()
                    .HasMaxLength(120);

                entity.Property(p => p.Preco)
                    .HasPrecision(18, 2);

                entity.ToTable("Produtos");
            });

            // =========================
            // CONFIGURAÇÃO: PEDIDO
            // =========================
            modelBuilder.Entity<Pedido>(entity =>
            {

                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id)
                    .ValueGeneratedOnAdd();

                entity.ToTable("Pedidos");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.DataCriacao)
                    .HasColumnType("datetime2");

                entity.Property(p => p.IsFechado)
                    .HasDefaultValue(false);
            });

            // =========================
            // CONFIGURAÇÃO: ITEM PEDIDO
            // =========================
            modelBuilder.Entity<ItemPedido>(entity =>
            {
                entity.ToTable("ItensPedido");

                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id)
                    .ValueGeneratedOnAdd();

                entity.HasKey(i => i.Id);

                entity.Property(i => i.Quantidade)
                    .IsRequired();

                // Relação: Item -> Produto
                entity.HasOne(i => i.Produto)
                    .WithMany()
                    .HasForeignKey(i => i.ProdutoId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relação: Item -> Pedido
                entity.HasOne<Pedido>()
                    .WithMany(p => p.Itens)
                    .HasForeignKey(i => i.PedidoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
