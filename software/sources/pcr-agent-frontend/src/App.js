import { useState, useEffect } from 'react';
import './App.css';
import Sidebar from './components/Sidebar/Sidebar';
import Enti from './components/Enti/Enti';
import Variabili from './components/Variabili/Variabili';

function App() {
  const [snackbar, setSnackbar] = useState({ messaggio: '', tipo: '', visibile: false });
  const [selectedApparato, setSelectedApparato] = useState(null);
  const [enteAttivo, setEnteAttivo] = useState(null);

  // { enteId: [varId1, varId2, ...] }
  const [selezioniPerEnte, setSelezioniPerEnte] = useState({});

  // Memorizza le variabili caricate per ogni ente visitato
  const [variabiliPerEnte, setVariabiliPerEnte] = useState({});

  useEffect(() => {
    setEnteAttivo(null);
    setSelezioniPerEnte({});
    setVariabiliPerEnte({});
  }, [selectedApparato]);

  const handleClickEnte = (ente) => {
    if (!ente) return;
    if (enteAttivo?.id === ente.id) {
      setEnteAttivo(null);
    } else {
      setEnteAttivo(ente);
    }
  };

  const handleResetSelezioni = () => {
    setSelezioniPerEnte({});
  };

  const handleChangeSelezione = (nuoviIds) => {
    if (!enteAttivo) return;
    setSelezioniPerEnte(prev => ({
      ...prev,
      [enteAttivo.id]: nuoviIds
    }));
  };

  // Chiamato da Variabili quando carica le variabili di un ente
  const handleVariabiliCaricate = (enteId, variabili) => {
    setVariabiliPerEnte(prev => ({
      ...prev,
      [enteId]: variabili
    }));
  };

  const entiConVariabiliAttive = Object.entries(selezioniPerEnte)
    .filter(([, ids]) => ids.length > 0)
    .map(([enteId]) => Number(enteId));

  const varIdsEnteAttivo = enteAttivo ? (selezioniPerEnte[enteAttivo.id] || []) : [];

  const showSnackbar = (messaggio, tipo) => {
    setSnackbar({ messaggio, tipo, visibile: true });
    setTimeout(() => setSnackbar(prev => ({ ...prev, visibile: false })), 3000);
  };

  return (
    <>
      <h1 className="app-title">PCR Agent</h1>
      <div className="app-wrapper">
        <div className="app-container">

          <div className="panel panel--sidebar">
            <Sidebar
              onShowSnackbar={showSnackbar}
              onSelectApparato={setSelectedApparato}
              selectedId={selectedApparato?.id}
            />
          </div>

          <div className="panel-divider" />

          <div className="panel panel--center">
            <Enti
              selectedApparato={selectedApparato}
              onShowSnackbar={showSnackbar}
              onClickEnte={handleClickEnte}
              enteAttivoId={enteAttivo?.id}
              entiConVariabiliAttive={entiConVariabiliAttive}
              onResetSelezioni={handleResetSelezioni}        
              hasSelezioni={entiConVariabiliAttive.length > 0} 
            />
          </div>

          <div className="panel-divider" />

          <div className="panel panel--right">
            <Variabili
              enteAttivo={enteAttivo}
              varIdsSelezionati={varIdsEnteAttivo}
              onChangeSelezione={handleChangeSelezione}
              selezioniPerEnte={selezioniPerEnte}
              variabiliPerEnte={variabiliPerEnte}
              onVariabiliCaricate={handleVariabiliCaricate}
              onShowSnackbar={showSnackbar}
            />
          </div>

        </div>
      </div>

      <div className={`snackbar snackbar--${snackbar.tipo} ${snackbar.visibile ? 'snackbar--show' : ''}`}>
        {snackbar.messaggio}
      </div>
    </>
  );
}

export default App;