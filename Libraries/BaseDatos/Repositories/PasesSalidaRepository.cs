using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BaseDatos.Repositories;

public class PasesSalidaRepository : Repository
{
    /*
     a) Insertar un pase de salida
    b) Modificar un pase de salida
    c) Eliminar un pase de salida
    d) Consultar un pase de salida
    e) Consultar los pases de un alumno
    */
    private readonly IMongoCollection<PasesSalida> pases;
       public PasesSalidaRepository(IMongoClient client, IOptions<MongoDbSettings> options) : base(client, options)
    {
         var db = client.GetDatabase(options.Value.DatabaseName);
        this.pases = db.GetCollection<PasesSalida>("pases-salida");
    }

    public async Task Insertar(PasesSalida item)
    {
        return this.pases.InsertOneAsync(item);
    }

    public async Task Modificar(PasesSalida item)
    {
        await this.pases.UpdateOneAsync(
            x => x.Id == item.Id,
            Builders<PasesSalida>.Update
                .Set(x => x.Fecha, item.Fecha))
                .Set(x => x.Motivo, item.Motivo)
                .Set(x => x.NombreTutor, item.NombreTutor)
                .Set(x => x.Parentesco, item.Parentesco)
                .Set(x => x.Telefono, item.Telefono)
               .Set(x => x.Comentarios, item.Comentarios)
        );
    }

    public async Task Eliminar(ObjectId id)
    {
        await this.pases.DeleteOneAsync(x => x.Id == id);
    }

     public async Task<PasesSalida> Consultar(ObjectId id)
    {
        var respuesta =await this.pases.FindAsync(x => x.Id == id);
        var pase = await respuesta.FirstOrDefaultAsync();
        return pase;
    }

    public async Task<List<PasesSalida>> ListarPasesAlumno(long numControl)
    {
        var respuesta =await this.pases.FindAsync(x => x.NumControl == numControl);
        var pases = await respuesta.ToListAsync();
        return pases;
    }
}