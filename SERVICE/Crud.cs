using NeoGenesis.DATA;
using NeoGenesis.MODELS;

namespace NeoGenesis.SERVICE;

public class Crud
    {
        public class DinosaurioService
        {
            private readonly AppDbContext _db;

            public DinosaurioService(AppDbContext contexto)
            {
                _db = contexto;
            }

            // Métodos aquí
        }
    }