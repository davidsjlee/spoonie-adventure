# spoonie-adventure

## Unity project
Export straight into public/game/Build/ of pretty-in-pain-studio and name the product so the files are game.* (or change the URLs in the component to match).

- File → Build Profiles → Web, then Player Settings → Publishing Settings: Gzip, decompression fallback off.
- Assets/Plugins/WebGL/ScoreBridge.jslib calls window.onUnityGameOver(score) when that function exists.
- ScoreManager.OnGameOver calls SubmitScoreToWeb only under UNITY_WEBGL && !UNITY_EDITOR. In the editor it logs the score.
That is enough to playtest in the editor without a WebGL build. The log line is the stand-in for the no-op API.

## Day-to-day loop
- Press Play in the Unity Editor. Confirm OnGameOver logs the score.
- When gameplay is stable, build WebGL into public/game/Build/.
- Run npm run dev and open /. The canvas should fill the bezel. Finish a run and confirm the browser calls POST /api/scores and gets stored: false.
- Open Biography, then Home again. The instance should quit on the way out and boot cleanly on the way back.
- Deploy the Next app as usual. Generate the WebGL files on the machine that deploys, or add them in CI later. Vercel uses the vercel.json headers for the .gz files.

## Later, when a database exists
- Swap store.ts for a real ScoreStore. Keep the POST body and the { ok, stored } response.
- Add GET /api/scores and a leaderboard inside the screen. onScoreSaved refreshes that list.
- Attach a player id only if scores become per-user. Anonymous scores can stay a single number until then.
- To hit the API from the Unity Editor, POST http://localhost:3000/api/scores from the #else block and allow that origin on the route.
- Cabinet joystick and buttons stay decorative until you explicitly map them into Unity. Web → game config (mute, player name) goes through SendMessage on the instance you already keep.
- Turn on WebGL threads only if you need them. That adds cross-origin isolation headers and a separate pass.
