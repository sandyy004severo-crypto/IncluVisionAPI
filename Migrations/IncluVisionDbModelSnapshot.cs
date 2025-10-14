
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using IncluVisionAPI.Data;
using IncluVisionAPI.Models;

#nullable disable

namespace IncluVisionAPI.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class IncluVisionDbModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("IncluVisionAPI.Models.Candidato", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                b.HasKey("Id");
                b.ToTable("Candidatos");
            });

            modelBuilder.Entity("IncluVisionAPI.Models.Denuncia", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                b.HasKey("Id");
                b.ToTable("Denuncias");
            });

            modelBuilder.Entity("IncluVisionAPI.Models.IndicadorDiversidade", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                b.HasKey("Id");
                b.ToTable("Indicadores");
            });

            modelBuilder.Entity("IncluVisionAPI.Models.Treinamento", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                b.HasKey("Id");
                b.ToTable("Treinamentos");
            });
        }
    }
}
