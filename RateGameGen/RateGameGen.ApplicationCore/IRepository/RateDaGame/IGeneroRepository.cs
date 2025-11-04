
using System;
using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.CP.RateDaGame;

namespace RateGameGen.ApplicationCore.IRepository.RateDaGame
{
public partial interface IGeneroRepository
{
void setSessionCP (GenericSessionCP session);

GeneroEN ReadOIDDefault (int id
                         );

void ModifyDefault (GeneroEN genero);

System.Collections.Generic.IList<GeneroEN> ReadAllDefault (int first, int size);



int New_ (GeneroEN genero);

void Modify (GeneroEN genero);


void Destroy (int id
              );


GeneroEN ReadOID (int id
                  );


System.Collections.Generic.IList<GeneroEN> ReadAll (int first, int size);
}
}
