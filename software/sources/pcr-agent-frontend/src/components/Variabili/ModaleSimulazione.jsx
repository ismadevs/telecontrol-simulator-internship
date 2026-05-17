import { X, RefreshCcw } from "lucide-react";
import { useState, useEffect } from "react";

function ModaleSimulazione({ isOpen, onClose, variabiliSelezionate, onAvvia }) {
  const [configurazioni, setConfigurazioni] = useState({});

  // Stato per l'intervallo di tempo globale (valido per tutte le variabili periodiche)
  const [intervalloGlobale, setIntervalloGlobale] = useState("5");
 
  useEffect(() => {
  if (isOpen && variabiliSelezionate.length > 0) {
    const configIniziale = {};
    variabiliSelezionate.forEach((v) => {
      configIniziale[v.id] = {
        variabileId: v.id,
        idOriginale: v.id,        
        enteId: v.enteId,         
        kName: v.kName,
        kDescription: v.kDescription || v.kName,
        nomeEnte: v.nomeEnte,
        apparatoId: v.apparatoId,
        description: v.kDescription || v.kName,
        level: String(v.level),
        valore: "0",
        ondaQuadra: false,
        usaRandom: false,
        valoreMin: "0",
        valoreMax: "100",
        severity: "L",
        inviaRipetutamente: true,
        intervalloSecondi: "5",
      };
    });
    setConfigurazioni(configIniziale);
  }
}, [isOpen, variabiliSelezionate]);

  const updateConfig = (id, field, value) => {
    setConfigurazioni((prev) => ({
      ...prev,
      [id]: { ...prev[id], [field]: value },
    }));
  };
 
    const gestoreAvvio = () => {
    const payloadVariabili = Object.values(configurazioni).map(c => {
      // Rimossa la proprietà intervalloSecondi dalla singola variabile perché non esiste più nel BE
      const { intervalloSecondi, ...rest } = c; 
      return {
        ...rest,
        valore: parseFloat(c.valore) || 0,
        valoreMin: parseFloat(c.valoreMin) || 0,
        valoreMax: parseFloat(c.valoreMax) || 0
      };
    });
    
    // Passiamo al componente padre SIA le variabili SIA l'intervallo globale
    onAvvia(payloadVariabili, parseInt(intervalloGlobale, 10) || 5);
  };

  if (!isOpen) return null;

  const varL2 = variabiliSelezionate.filter(v => String(v.level) === "2");
  const varL3 = variabiliSelezionate.filter(v => String(v.level) === "3");

  const renderCardVariabile = (v, config) => (
    <div key={v.id} className="simulazione-card">
      <div className="simulazione-card-header">
      {/* Formato NomeEnte - NomeVariabile */}
      <h4 className="var-name">
        <span className="ente-label">{v.nomeEnte}</span> - {v.kName}
      </h4>
      <span className="level-tag">L{v.level}</span>
    </div>

      <div className="simulazione-card-content">
        <div className="config-row">
          <div className="config-item">
            <label>Severity:</label>
            <select className="small-select" value={config.severity} onChange={(e) => updateConfig(v.id, "severity", e.target.value)}>
              <option value="L">Low</option>
              <option value="M">Medium</option>
              <option value="H">High</option>
            </select>
          </div>

          <div className="config-item checkbox-group">
            <label className="checkbox-label">
              <input type="checkbox" checked={config.inviaRipetutamente} onChange={(e) => updateConfig(v.id, "inviaRipetutamente", e.target.checked)} />
              Invio Ripetuto
            </label>
          </div>
        </div>

        <hr className="divider" />

        {String(v.level) === "2" && (
          <div className="config-row">
            <label className="checkbox-label">
              <input type="checkbox" checked={config.ondaQuadra} onChange={(e) => updateConfig(v.id, "ondaQuadra", e.target.checked)} />
              Onda Quadra (0 → 1 → 0)
            </label>
            {!config.ondaQuadra && (
              <div className="config-item">
                <label>Valore Fisso:</label>
                <select className="small-select" value={config.valore} onChange={(e) => updateConfig(v.id, "valore", e.target.value)}>
                  <option value={0}>0</option>
                  <option value={1}>1</option>
                </select>
              </div>
            )}
          </div>
        )}

        {String(v.level) === "3" && (
          <div className="config-row">
            <label className="checkbox-label">
              <input type="checkbox" checked={config.usaRandom} onChange={(e) => updateConfig(v.id, "usaRandom", e.target.checked)} />
              Usa Valore Random
            </label>
            {config.usaRandom ? (
              <div className="config-item random-inputs">
                <label>Min: <input type="number" value={config.valoreMin} onChange={(e) => updateConfig(v.id, "valoreMin", e.target.value)} /></label>
                <label>Max: <input type="number" value={config.valoreMax} onChange={(e) => updateConfig(v.id, "valoreMax", e.target.value)} /></label>
              </div>
            ) : (
              <div className="config-item">
                <label>Valore Fisso:</label>
                <input type="number" className="input-fisso" value={config.valore} onChange={(e) => updateConfig(v.id, "valore", e.target.value)} />
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );

  // Controlla se c'è almeno una variabile periodica per attivare/disattivare l'input
  const hasPeriodic = Object.values(configurazioni).some(c => c.inviaRipetutamente || c.ondaQuadra);
 
  return (
    <div className="modale-overlay" style={{ zIndex: 1000 }}>
      <div className="modale-box modale-simulazione-box">
        <div className="modale-header">
          <h3>Configurazione Invio Variabili</h3>
          <button className="btn-close" onClick={onClose}>
            <X size={20} />
          </button>
        </div>

        <div className="simulazione-body">

          {/* COLONNA SINISTRA: LIVELLO 2 */}
          <div className="simulazione-colonna">
            <div className="colonna-header">
              <h4>Allarmi (Livello 2)</h4>
              <span className="badge-count">{varL2.length}</span>
            </div>
            <div className="colonna-content">
              {varL2.length > 0 
                ? varL2.map((v) => configurazioni[v.id] && renderCardVariabile(v, configurazioni[v.id]))
                : <p className="empty-column-msg">Nessun allarme selezionato</p>
              }
            </div>
          </div>

          <div className="simulazione-colonna">
            <div className="colonna-header">
              <h4>Misure (Livello 3)</h4>
              <span className="badge-count">{varL3.length}</span>
            </div>
            <div className="colonna-content">
              {varL3.length > 0 
                ? varL3.map((v) => configurazioni[v.id] && renderCardVariabile(v, configurazioni[v.id]))
                : <p className="empty-column-msg">Nessuna misura selezionata</p>
              }
            </div>
          </div>
        </div>

        <div className="modale-footer">
          
          {/* SEZIONE SINISTRA: Controllo Intervallo (Stile Bottone) */}
          <div className={`global-interval-control ${!hasPeriodic ? 'is-disabled' : ''}`}>
            <span className="global-interval-label">
              <RefreshCcw size={16} strokeWidth={2.5} />
              Ciclo ogni
            </span>
            
            <input 
              type="number" 
              min="1" 
              className="global-interval-input-minimal"
              value={intervalloGlobale} 
              onChange={(e) => setIntervalloGlobale(e.target.value)} 
              disabled={!hasPeriodic}
            />
            
            <span className="global-interval-label">secondi</span>
          </div>

          {/* SEZIONE DESTRA: Bottoni Annulla e Invia */}
          <div className="modale-footer-actions">
            <button className="btn-secondary" onClick={onClose}>Annulla</button>
            <button className="btn-variabili-primary btn-avvio-sim" onClick={gestoreAvvio}>
              Invia Variabili
            </button>
          </div>
          
        </div>
        
      </div>
    </div>
  );
}

export default ModaleSimulazione;