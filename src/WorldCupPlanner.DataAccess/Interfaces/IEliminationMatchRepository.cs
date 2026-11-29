using WorldCupPlanner.Domain;

namespace WorldCupPlanner.DataAccess.Interfaces;

public interface IEliminationMatchRepository
{
    Match? GetById(int id);
    IReadOnlyCollection<Match> GetByPhase(Phase phase);
    IReadOnlyCollection<Match> GetAll();
    // Los repositorios EF lo resuelven con un EXISTS.
    bool Any();
    // Id mas alto guardado, null si no hay eliminatorias. EF: un MAX.
    int? MaxMatchId();
    // Ids de los partidos que ya son fuente (MatchHome/MatchAway) de una ronda siguiente. EF: proyecta solo las dos FK.
    IReadOnlySet<int> GetSourceMatchIds();
    void Add(Match match);
    void Update(Match match);
    void Delete(Match match);
    bool ExistsById(int id);
    void Clear();
}