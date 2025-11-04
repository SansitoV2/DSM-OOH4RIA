
using System;
using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.CP.RateDaGame;

namespace RateGameGen.ApplicationCore.IRepository.RateDaGame
{
public partial interface IPlataformaRepository
{
void setSessionCP (GenericSessionCP session);

PlataformaEN ReadOIDDefault (int id
                             );

void ModifyDefault (PlataformaEN plataforma);

System.Collections.Generic.IList<PlataformaEN> ReadAllDefault (int first, int size);



int New_ (PlataformaEN plataforma);

void Modify (PlataformaEN plataforma);


void Destroy (int id
              );


PlataformaEN ReadOID (int id
                      );


System.Collections.Generic.IList<PlataformaEN> ReadAll (int first, int size);
}
}
