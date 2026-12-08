using Fidepolis.Entities;

namespace Fidepolis.Business;

// Funcion junto con la indicacion de si el visitante puede elegir asientos en ella
public sealed record ShowtimeAvailability(Showtime Showtime, bool CanSelect);
