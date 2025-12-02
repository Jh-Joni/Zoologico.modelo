using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ZooLOgico.Modelo;

    public class ModeloAPIContext : DbContext
    {
        public ModeloAPIContext (DbContextOptions<ModeloAPIContext> options)
            : base(options)
        {
        }

        public DbSet<ZooLOgico.Modelo.Animal> Animales { get; set; } = default!;

public DbSet<ZooLOgico.Modelo.Especie> Especies { get; set; } = default!;

public DbSet<ZooLOgico.Modelo.Raza> Razas { get; set; } = default!;
    }
