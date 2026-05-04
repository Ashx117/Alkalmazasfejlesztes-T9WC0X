# Elevator pitch — Film katalógus projekt

> Cél: 60–120 mp. Az alábbi szöveg normál tempóban kb. **95 másodperc**. Időkeret-bontás (a pdf szerint): 10–15 mp bemutatkozás, 15–25 mp probléma, 20–30 mp megoldás, 10–20 mp eredmények, 10–15 mp zárás. A *[…]* megjegyzések rendezői / vizuális tippek, a felvételbe **ne** kerüljenek bele.

---

## Teljes szöveg (felolvasható, kb. 95 mp)

### Bemutatkozás — kb. 12 mp
*[Kamerába nézve, mosoly. Háttérben opcionálisan egy screenshot a film listáról.]*

Sziasztok, **[Neved]** vagyok, **[szak]** szakos hallgató. Az **Alkalmazásfejlesztési technológiák** tárgy keretében készítettem egy teljes, e2e filmkatalógus megoldást — fejlesztéstől a konténerizált telepítésig.

### Probléma — kb. 20 mp
A tárgy kiírása egyszerű, de valóságos: mutasd meg, hogy **végig tudsz vinni egy modern alkalmazást a fejlesztéstől az automatizált CI-pipeline-ig**. Ehhez nem elég egy monolit backend — **külön szolgáltatásokat**, **AI-ba illeszkedő integrációt** és **reprodukálható telepítést** is kell szállítani. Ez a valós iparági elvárás, és ezt egy hallgatói projekt ritkán fogja egybe.

### Megoldás és módszer — kb. 28 mp
*[Átvágás a docker compose kimenetre, majd a frontendre.]*

A megoldás **monorepo**, amiben négy futó komponens található:

- egy **Angular 21** frontend két nézettel és szerveroldali lapozással,
- két **ASP.NET 10** microservice (**movie** és **review**), mindkettő **MongoDB 8** mögött,
- és egy **saját MCP szerver**, ami négy toollal — `search_movies`, `get_movie_details`, `list_reviews`, `add_review` — **bármely AI kliensnek** (pl. Cursornak) odaadja a katalógust.

Minden komponens **Docker-be csomagolva**, egy **`docker compose up`** elindítja a teljes stacket, **`main` push** után pedig a **GitHub Actions** automatikusan pusholja az image-eket **ghcr.io-ra**.

### Eredmény — kb. 18 mp
A kézzel fogható eredmény:

- a **négyes szintű** feladatkiírás **teljes lefedése** (FE + microservice BE + MCP),
- **36 előre betöltött film**, működő értékelés-űrlap és lapozás,
- **zöld CI** build-del, teszttel és image-push-sal.

A legnagyobb érték számomra, hogy **ugyanezt a mintát egy éles projektben is használhatnám**: ez a minta egy az egyben skálázható további szolgáltatásokkal, és Kubernetes irányba is nyitva áll.

### Zárás — kb. 12 mp
*[Kamerába, határozottan.]*

Ha kíváncsi vagy, hogyan kapcsolódik egy MCP-szerver egy Angular UI-hoz és microservice-ekhez **anélkül**, hogy a rendszer bonyolulttá válna — nézd meg a **demót** és a **user-guide-ot** a repóban. **Köszönöm a figyelmet**, és **szívesen fogadom a visszajelzést**.

---

## Rövidebb, ~60 mp-es változat (backup)

> Ha az időmérésnél 90 mp fölé kerülsz, használd ezt.

Sziasztok, **[Neved]** vagyok, **[szak]** szakos. Az **Alkalmazásfejlesztési technológiák** tárgyra egy teljes, e2e **filmkatalógust** építettem.

A kiírás négyes szintje **három dolgot** követel meg egyszerre: microservice backendet, saját **MCP** szervert és konténerizált, **CI/CD-vel automatizált** szállítást — ezt hallgatói projektek ritkán fedik le együtt.

A megoldásom egy **monorepo**: **Angular 21** frontend két nézettel és lapozással, két **ASP.NET 10** microservice — movie és review — **MongoDB 8**-cal, és egy saját **MCP szerver** négy toollal, amivel AI kliensek is tudnak keresni és értékelést írni. Minden Dockerben fut, egy paranccsal indul, és **GitHub Actions** pusholja az image-eket **ghcr.io-ra**.

Az eredmény: működő demó 36 előre betöltött filmmel, zöld CI-val és olyan mintával, amit éles projekten is ugyanígy el tudnék indítani. **Kíváncsi vagyok a visszajelzésedre — köszi.**

---

## Előadási tippek

- **Tempó**: ~145–160 szó/perc. A szöveg kb. **230 szó**, 95 mp célidővel.
- **Mikroszünet**: minden `**félkövér**` állítás után fél másodperc.
- **Vizuális támasz (opcionális)**: 1) film lista képernyő, 2) `docker compose up` kimenet vagy CI zöld pipák, 3) MCP tool hívás Cursorban. Egy kép **5–8 mp-ig** legyen fent.
- **Nyelvezet**: a „microservice”, „MCP”, „CI/CD” belekerülhet, de a nézőnek mindegyikhez legyen fél mondat kontextus (ez a szövegben benne van).
- **Megvilágítás / hang**: szemmagasságú kamera, elölről érkező fény, csendes szoba. Egy külső mikrofon sokat dob.
- **Felvétel**: 3–5 próba, majd 2–3 éles felvétel. A legjobbat vágd meg fej/lábon — ne középen.
- **Zárás**: a „visszajelzést kérek” mondatot **kamerába**, **mosolyogva** mondd.

## Önellenőrző lista az értékelési rubrika szerint (0–100%)

- [ ] **Bemutatkozás (10)** — név, szak, tárgy, feladatkiírás röviden
- [ ] **Probléma (15)** — miért nem triviális a kiírás
- [ ] **Megoldás és eredmény (20)** — kulcslépések, architektúra vázlat
- [ ] **Módszer és eszközök (10)** — Angular, ASP.NET, MongoDB, Docker, GitHub Actions, MCP SDK
- [ ] **Eredmények (10)** — mi a kézzel fogható kimenet, hol használható
- [ ] **Előadás mód/szerkezet (15)** — tempó, mikroszünetek, hangsúly
- [ ] **Idő (20)** — 60–120 mp-en belül
