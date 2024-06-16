WATCHER.192 a pour ambition d'être une solution innovante de monitoring de serveurs informatiques et d'infrastructures réseaux.

Architecture :

- Agent -> Le projet application console permettant de monitorer les différents appareils
- Web -> Le projet Blazor WebAssembly permettant à l'utilisateur d'intéragir avec la solution
- Data -> Le projet comportant toutes les classes nécessaires pour assurer la communication avec la base de donnée
- Server -> Le projet API permettant de faire la liaison entre l'agent, le client et la base de données
- Shared -> Le projet permettant de partagers les informations communes à chaque projet (dtos et autres)