import { Layers, X, Pencil, Trash2 } from 'lucide-react';
import './Enti.css';
import { useState, useEffect } from 'react';
import AlberoEnti from './AlberoEnti';

function Enti({ selectedApparato, onShowSnackbar, onClickEnte, enteAttivoId, entiConVariabiliAttive = [], onResetSelezioni, hasSelezioni }) {

  // ─── STATI LOCALI: MODALE AGGIUNTA ──────────────────────────────────────────
  const [isModaleAggiungiOpen, setIsModaleAggiungiOpen] = useState(false);
  const [nuovoEnteNome, setNuovoEnteNome] = useState('');
  const [genitoreSelezionato, setGenitoreSelezionato] = useState('null');
  const [templateSelezionato, setTemplateSelezionato] = useState('');
  const [templates, setTemplates] = useState([]);

  // ─── STATI LOCALI: MODALE FILTRI ────────────────────────────────────────────
  const [isModaleFiltroOpen, setIsModaleFiltroOpen] = useState(false);

  // ─── STATI LOCALI: MODALE ELIMINA ───────────────────────────────────────────
  const [isModaleEliminaOpen, setIsModaleEliminaOpen] = useState(false);
  const [enteDaEliminare, setEnteDaEliminare] = useState(null);

  // ─── STATI LOCALI: MODALE MODIFICA ──────────────────────────────────────────
  const [isModaleModificaOpen, setIsModaleModificaOpen] = useState(false);
  const [enteInModifica, setEnteInModifica] = useState(null);
  const [editNome, setEditNome] = useState('');
  const [editTemplate, setEditTemplate] = useState('');

  const [testoRicercaDraft, setTestoRicercaDraft] = useState('');
  const [gerarchiaDraft, setGerarchiaDraft] = useState('tutti');
  const [filtroApplicato, setFiltroApplicato] = useState('');
  const [gerarchiaApplicata, setGerarchiaApplicata] = useState('tutti');

  const [enti, setEnti] = useState([]);
  const [isLoading, setIsLoading] = useState(false);

  // ─── CICLO DI VITA E CHIAMATE API ───────────────────────────────────────────

  useEffect(() => {
    const caricaTemplates = async () => {
      try {
        const response = await fetch('http://localhost:5096/api/TemplateDevice');
        if (response.ok) {
          const data = await response.json();
          setTemplates(data);
        }
      } catch (error) {
        console.error("Errore nel caricamento dei template:", error);
      }
    };
    caricaTemplates();
  }, []);

  useEffect(() => {
    setTestoRicercaDraft('');
    setFiltroApplicato('');
    setGerarchiaDraft('tutti');
    setGerarchiaApplicata('tutti');

    if (selectedApparato) {
      caricaEnti();
    } else {
      setEnti([]);
    }
  }, [selectedApparato]);

  const caricaEnti = async () => {
    setIsLoading(true);
    try {
      const response = await fetch(`http://localhost:5096/api/apparati/${selectedApparato.id}/enti`);
      if (response.ok) {
        const data = await response.json();
        setEnti(data);
      } else {
        onShowSnackbar("Errore nel caricamento degli enti", "errore");
      }
    } catch (error) {
      console.error("Errore nel caricamento enti:", error);
      onShowSnackbar("Errore di connessione col server", "errore");
    } finally {
      setIsLoading(false);
    }
  };

  // ─── MOTORE DI FILTRAGGIO ───────────────────────────────────────────────────

  const entiDaMostrare = enti.filter((ente) => {
    let passaTesto = true;
    const term = filtroApplicato.toLowerCase().trim();
    if (term) {
      passaTesto = ente.displayName.toLowerCase().includes(term);
    }

    let passaGerarchia = true;
    if (gerarchiaApplicata === "padri") {
      passaGerarchia = ente.parentId === selectedApparato.id;
    } else if (gerarchiaApplicata === "figli") {
      passaGerarchia = ente.parentId !== selectedApparato.id;
    }

    return passaTesto && passaGerarchia;
  });


  // ─── GESTORI EVENTI (HANDLERS) ──────────────────────────────────────────────

  const gestoreApplicaFiltri = () => {
    setFiltroApplicato(testoRicercaDraft);
    setGerarchiaApplicata(gerarchiaDraft);
    setIsModaleFiltroOpen(false);
  };

  const gestoreAzzeraFiltri = () => {
    setTestoRicercaDraft('');
    setFiltroApplicato('');
    setGerarchiaDraft('tutti');
    setGerarchiaApplicata('tutti');
    setIsModaleFiltroOpen(false);
  };

  const gestoreSalvataggio = async () => {
    if (!nuovoEnteNome.trim()) {
      onShowSnackbar("Inserisci un nome valido!", "errore");
      return;
    }
    if (!templateSelezionato || templateSelezionato === "") {
      onShowSnackbar("Seleziona un modello di dispositivo (Template)!", "errore");
      return;
    }

    const datiDaInviare = {
      nome: nuovoEnteNome.trim(),
      parentId: (genitoreSelezionato === 'null' || genitoreSelezionato === "") ? null : Number(genitoreSelezionato),
      apparatoId: Number(selectedApparato.id),
      templateName: templateSelezionato
    };

    try {
      const response = await fetch('http://localhost:5096/api/enti', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(datiDaInviare)
      });

      if (response.status === 201) {
        await caricaEnti();
        onShowSnackbar("Ente aggiunto correttamente", "successo");
        setIsModaleAggiungiOpen(false);
        setNuovoEnteNome('');
        setGenitoreSelezionato('null');
      } else if (response.status === 400) {
        const errorData = await response.json();
        onShowSnackbar(errorData.messaggio || "Dati non validi", "errore");
      } else {
        onShowSnackbar("Errore imprevisto durante il salvataggio", "errore");
      }
    } catch (error) {
      console.error("Errore nel salvataggio:", error);
      onShowSnackbar("Errore di connessione col server", "errore");
    }
  };

  let conteggioFiltriAttivi = 0;
  if (filtroApplicato !== '') conteggioFiltriAttivi++;
  if (gerarchiaApplicata !== 'tutti') conteggioFiltriAttivi++;

  const apriModaleElimina = (ente) => {
    setEnteDaEliminare(ente);
    setIsModaleEliminaOpen(true);
  };

  const gestoreConfermaEliminazione = async () => {
    try {
      const response = await fetch(`http://localhost:5096/api/enti/${enteDaEliminare.id}`, {
        method: 'DELETE',
      });
      if (response.status === 204) {
        onShowSnackbar("Ente eliminato con successo", "successo");
        // Se l'ente eliminato era quello attivo, resettalo
        if (enteAttivoId === enteDaEliminare.id) {
          onClickEnte(enteDaEliminare); // lo deseleziona
        }
        await caricaEnti();
        setIsModaleEliminaOpen(false);
        setEnteDaEliminare(null);
      } else {
        const errorData = await response.json();
        onShowSnackbar(errorData.messaggio || "Errore durante l'eliminazione", "errore");
      }
    } catch (error) {
      console.error("Errore nell'eliminazione:", error);
      onShowSnackbar("Errore di connessione col server", "errore");
    }
  };

  const apriModaleModifica = (ente) => {
    setEnteInModifica(ente);
    setEditNome(ente.nome);
    setEditTemplate(ente.templateName);
    setIsModaleModificaOpen(true);
  };

  const gestoreSalvataggioModifica = async () => {
    if (!editNome.trim()) {
      onShowSnackbar("Il nome non può essere vuoto!", "errore");
      return;
    }
    if (!editTemplate) {
      onShowSnackbar("Seleziona un modello di dispositivo (Template)!", "errore");
      return;
    }

    const datiDaInviare = {
      nome: editNome.trim(),
      templateName: editTemplate
    };

    try {
      const response = await fetch(`http://localhost:5096/api/enti/${enteInModifica.id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(datiDaInviare)
      });

      if (response.status === 200) {
        onShowSnackbar("Ente modificato con successo", "successo");
        if (selectedEntiIds.includes(enteInModifica.id)) {
          onToggleEnte(enteInModifica); // rimuove
          onToggleEnte({ ...enteInModifica, nome: editNome, templateName: editTemplate }); // aggiunge aggiornato
        }
        await caricaEnti();
        setIsModaleModificaOpen(false);
        setEnteInModifica(null);
      } else {
        const errorData = await response.json();
        onShowSnackbar(errorData.messaggio || "Errore durante la modifica", "errore");
      }
    } catch (error) {
      console.error("Errore nella modifica:", error);
      onShowSnackbar("Errore di connessione col server", "errore");
    }
  };

  // ─── RENDER DEL COMPONENTE ────────────────────────────────────────────

  return (
    <div className="enti-panel">
      <div className="panel__header">
        <Layers size={18} />
        <h2>{selectedApparato ? `Enti - ${selectedApparato.nome}` : "Enti"}</h2>
        {hasSelezioni && (
          <button
            className="btn-reset-selezioni"
            onClick={onResetSelezioni}
            title="Deseleziona tutte le variabili"
          >
            Deseleziona tutte le variabili
          </button>
        )}
      </div>

      {!selectedApparato ? (
        <div className="panel__placeholder">
          Seleziona un apparato per visualizzarne i relativi enti
        </div>
      ) : (
        <>
          <div style={{ flex: 1, display: "flex", flexDirection: "column", minHeight: 0 }}>

            {isLoading && (
              <div style={{ margin: "auto", color: "#888888", fontSize: "13.5px" }}>
                Caricamento in corso...
              </div>
            )}

            {!isLoading && entiDaMostrare.length === 0 && enti.length > 0 && (
              <div style={{ margin: "auto", color: "#888888", fontSize: "13.5px" }}>
                Nessun ente corrisponde ai filtri.
              </div>
            )}

            {!isLoading && enti.length === 0 && (
              <div style={{ margin: "auto", color: "#888888", fontSize: "13.5px", textAlign: "center", padding: "1rem" }}>
                Nessun ente presente nell'apparato selezionato.
              </div>
            )}

            {!isLoading && entiDaMostrare.length > 0 && (
              <AlberoEnti
                entiPiatti={entiDaMostrare}
                enteAttivoId={enteAttivoId}
                entiConVariabiliAttive={entiConVariabiliAttive}
                onClickEnte={onClickEnte}
                apriModaleModifica={apriModaleModifica}
                apriModaleElimina={apriModaleElimina}
              />
            )}

          </div>

          <div className="enti__bottom">
            <button
              className="btn-enti-secondary"
              onClick={() => setIsModaleFiltroOpen(true)}
              style={conteggioFiltriAttivi > 0 ? { fontWeight: "bold" } : {}}
            >
              {conteggioFiltriAttivi > 0
                ? `Filtri Attivi (${conteggioFiltriAttivi})`
                : "Filtra"}
            </button>

            <button
              className="btn-enti-primary"
              onClick={() => setIsModaleAggiungiOpen(true)}
            >
              Aggiungi Ente
            </button>
          </div>
        </>
      )}

      {/* ─── MODALI ─────────────────────────────────────────────────────────── */}

      {isModaleFiltroOpen && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Filtra Enti</h3>
              <button className="btn-close" onClick={() => setIsModaleFiltroOpen(false)}>
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <div className="input-group">
                <label>Cerca percorso o ente specifico</label>
                <input
                  type="text"
                  value={testoRicercaDraft}
                  onChange={(e) => setTestoRicercaDraft(e.target.value)}
                  placeholder="Es. dev1 o sensor-alfa"
                />
              </div>
              <div className="input-group">
                <label>Livello Gerarchico</label>
                <select
                  value={gerarchiaDraft}
                  onChange={(e) => setGerarchiaDraft(e.target.value)}
                >
                  <option value="tutti">Tutti gli enti</option>
                  <option value="padri">Solo Enti Padri (Radici)</option>
                  <option value="figli">Solo Enti Figli</option>
                </select>
              </div>
            </div>
            <div className="modale-footer">
              <button className="btn-secondary" onClick={gestoreAzzeraFiltri}>Azzera Filtri</button>
              <button className="btn-primary" onClick={gestoreApplicaFiltri}>Applica</button>
            </div>
          </div>
        </div>
      )}

      {isModaleAggiungiOpen && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Nuovo Ente in {selectedApparato.nome}</h3>
              <button className="btn-close" onClick={() => setIsModaleAggiungiOpen(false)}>
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <div className="input-group">
                <label>Nome Ente</label>
                <input
                  type="text"
                  value={nuovoEnteNome}
                  onChange={(e) => setNuovoEnteNome(e.target.value)}
                  placeholder="Es. dev1"
                />
              </div>
              <div className="input-group">
                <label>Template</label>
                <select
                  value={templateSelezionato}
                  onChange={(e) => setTemplateSelezionato(e.target.value)}
                >
                  <option value="">-- Seleziona un template --</option>
                  {templates.map((tpl) => (
                    <option key={tpl.id} value={tpl.name}>{tpl.name}</option>
                  ))}
                </select>
              </div>
              <div className="input-group">
                <label>Seleziona Genitore</label>
                <select
                  value={genitoreSelezionato}
                  onChange={(e) => setGenitoreSelezionato(e.target.value)}
                >
                  <option value="null">Nessuno (Ente Radice)</option>
                  {enti.map((ente) => (
                    <option key={ente.id} value={ente.id}>{ente.displayName}</option>
                  ))}
                </select>
              </div>
            </div>
            <div className="modale-footer">
              <button className="btn-secondary" onClick={() => setIsModaleAggiungiOpen(false)}>Annulla</button>
              <button className="btn-primary" onClick={gestoreSalvataggio}>Conferma</button>
            </div>
          </div>
        </div>
      )}

      {isModaleEliminaOpen && enteDaEliminare && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Conferma Eliminazione</h3>
              <button className="btn-close" onClick={() => setIsModaleEliminaOpen(false)}>
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <p style={{ fontFamily: "'Wix Madefor Text', sans-serif", fontSize: "14px", color: "#1a1a1a", margin: 0, lineHeight: "1.5" }}>
                Sei sicuro di voler eliminare l'ente <strong>{enteDaEliminare.nome}</strong>?
                <br /><br />
                <span style={{ color: "#ff4d4f", fontWeight: "600" }}>Attenzione:</span>{" "}
                verranno eliminati in modo irreversibile anche tutti i suoi eventuali sotto-nodi (figli).
              </p>
            </div>
            <div className="modale-footer">
              <button className="btn-secondary" onClick={() => setIsModaleEliminaOpen(false)}>Annulla</button>
              <button
                className="btn-primary"
                style={{ backgroundColor: "#ff4d4f", borderColor: "#ff4d4f" }}
                onClick={gestoreConfermaEliminazione}
              >
                Conferma
              </button>
            </div>
          </div>
        </div>
      )}

      {isModaleModificaOpen && enteInModifica && (
        <div className="modale-overlay">
          <div className="modale-box">
            <div className="modale-header">
              <h3>Modifica Ente</h3>
              <button className="btn-close" onClick={() => setIsModaleModificaOpen(false)}>
                <X size={20} />
              </button>
            </div>
            <div className="modale-body">
              <div className="input-group">
                <label>Nome Ente</label>
                <input
                  type="text"
                  value={editNome}
                  onChange={(e) => setEditNome(e.target.value)}
                  placeholder="Es. dev1"
                />
              </div>
              <div className="input-group">
                <label>Template</label>
                <select
                  value={editTemplate}
                  onChange={(e) => setEditTemplate(e.target.value)}
                >
                  <option value="">-- Seleziona un template --</option>
                  {templates.map((tpl) => (
                    <option key={tpl.id} value={tpl.name}>{tpl.name}</option>
                  ))}
                </select>
              </div>
            </div>
            <div className="modale-footer">
              <button className="btn-secondary" onClick={() => setIsModaleModificaOpen(false)}>Annulla</button>
              <button className="btn-primary" onClick={gestoreSalvataggioModifica}>Salva Modifiche</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

export default Enti;