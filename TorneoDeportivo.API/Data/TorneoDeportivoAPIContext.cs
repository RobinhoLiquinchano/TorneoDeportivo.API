using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Torneos.Modelos;

    public class TorneoDeportivoAPIContext : DbContext
    {
        public TorneoDeportivoAPIContext (DbContextOptions<TorneoDeportivoAPIContext> options)
            : base(options)
        {
        }

        public DbSet<Torneos.Modelos.Equipo> Equipo { get; set; } = default!;

public DbSet<Torneos.Modelos.Gol> Gol { get; set; } = default!;

public DbSet<Torneos.Modelos.Jugador> Jugador { get; set; } = default!;

public DbSet<Torneos.Modelos.Partido> Partido { get; set; } = default!;

public DbSet<Torneos.Modelos.Resultado> Resultado { get; set; } = default!;

public DbSet<Torneos.Modelos.Torneo> Torneo { get; set; } = default!;

public DbSet<Torneos.Modelos.TorneoEquipo> TorneoEquipo { get; set; } = default!;
    }
