using GymAPI.Manager.Data;
using GymAPI.Manager.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddControllers();

// Configuração da BD e Serviços usando os novos ficheiros organizados
builder.Services.AddDbContext<GinasioContext>(options =>
    options.UseSqlite("Data Source=ginasio.db"));

builder.Services.AddScoped<IGinasioService, GinasioSqliteService>();

var app = builder.Build();
app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();

// ==========================================
// ENDPOINTS (ROTAS)
// ==========================================

app.MapGet("/aulas", (IGinasioService ginasioService) => {
    return Results.Ok(ginasioService.ObterAulas());
});

app.MapPost("/reservas", (int? aulaId, IGinasioService ginasioService) => {
    if (aulaId == null)
        return Results.BadRequest(new { mensagem = "Pedido incorreto: o parâmetro 'aulaId' é obrigatório." });

    var aula = ginasioService.ObterAulas().FirstOrDefault(a => a.Id == aulaId);
    if (aula == null)
        return Results.BadRequest(new { mensagem = $"Pedido incorreto: a aula com o ID {aulaId} não existe." });

    var sucessoReserva = ginasioService.Reservar(aulaId.Value);
    if (!sucessoReserva) 
        return Results.Conflict(new { mensagem = "Impossível fazer reserva: não há vagas disponíveis." });
    
    return Results.Ok(new { mensagem = "Reserva efetuada com sucesso!" });
});

app.MapDelete("/reservas", (int? aulaId, IGinasioService ginasioService) => {
    if (aulaId == null)
        return Results.BadRequest(new { mensagem = "Pedido incorreto: o parâmetro 'aulaId' é obrigatório." });

    var aula = ginasioService.ObterAulas().FirstOrDefault(a => a.Id == aulaId);
    if (aula == null)
        return Results.BadRequest(new { mensagem = $"Pedido incorreto: a aula com o ID {aulaId} não existe." });

    var sucessoAnulacao = ginasioService.AnularReserva(aulaId.Value);
    if (!sucessoAnulacao) 
        return Results.Conflict(new { mensagem = "Impossível anular reserva: a turma já está com a lotação máxima." });
    
    return Results.Ok(new { mensagem = "Reserva anulada com sucesso! Vaga devolvida." });
});

app.MapControllers(); 

app.Run();