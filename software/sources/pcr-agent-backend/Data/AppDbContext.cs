using Microsoft.EntityFrameworkCore;
using pcr_agent_backend.Data;
using pcr_agent_backend.Models;

namespace pcr_agent_backend.Data;

public class AppDbContext : DbContext
{
    // Il costruttore che passa le opzioni (come la stringa di connessione) alla classe base
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Queste proprietà rappresentano le nostre vere e proprie tabelle nel DB
    public DbSet<Infrastruttura> Infrastruttura { get; set; }
    public DbSet<TemplateDevice> TemplateDevices { get; set; }
    public DbSet<Variabile> Variabili { get; set; }
}