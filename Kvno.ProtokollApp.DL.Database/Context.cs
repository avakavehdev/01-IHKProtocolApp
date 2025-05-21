namespace Kvno.ProtokollApp.DL.Database;

public class Context : DbContext, IDataProtectionKeyContext // DON'T REMOVE INTERFACE
{
    public Context()
    {
        // DON'T REMOVE THIS CONSTRUCTOR
        // DON'T CHANGE THE ORDER OF THE CONSTRUCTORS
    }

    public Context(DbContextOptions<Context> options)
       : base(options)
    {
        // DON'T REMOVE THIS CONSTRUCTOR
        // DON'T CHANGE THE ORDER OF THE CONSTRUCTORS
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //if(!optionsBuilder.IsConfigured)
        //{
        //    optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=ProtokollApp;Trusted_Connection=True;MultipleActiveResultSets=true;Trust Server Certificate=true");
        //}
    }

    public virtual DbSet<Cache> Cache { get; set; } = null!;  // DON'T REMOVE Cache property
    public virtual DbSet<Location> Locations { get; set; } = null!; 
    public virtual DbSet<Meeting>  Meetings { get; set; } = null!; 
    public virtual DbSet<Problem> Problems { get; set; } = null!; 
    public virtual DbSet<MentionedItem> MentionedItems { get; set; } = null!; 
    public virtual DbSet<MeetingTask> MeetingTasks { get; set; } = null!; 
    public virtual DbSet<Participant> Participants { get; set; } = null!; 
    public virtual DbSet<Meeting_Task_ParticipantRelation> Meeting_Task_ParticipantRelations  { get; set; } = null!; 
    public virtual DbSet<MeetingParticipantRelation> MeetingParticipantRelations  { get; set; } = null!; 

    public virtual DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!; // DON'T REMOVE DataProtectionKeys property

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("Relational:Collation", "Latin1_General_CI_AS");
        modelBuilder.HasDefaultSchema("dbo");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Context).Assembly);

        modelBuilder.Entity<Meeting>()
            .HasOne(r => r.ProtocolWriter)
            .WithMany(r => r.ProtocolWriterMeetings)
            .OnDelete(DeleteBehavior.NoAction);


        modelBuilder.Entity<Meeting>()
            .HasOne(r => r.MeetingLeader)
            .WithMany(r => r.LeaderMeetings)
            .OnDelete(DeleteBehavior.NoAction);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateOnly>()
                .HaveConversion<DateOnlyConverter>()
                .HaveColumnType("date");
    }

    public Task MigrateAsync() => Database.MigrateAsync();
}
