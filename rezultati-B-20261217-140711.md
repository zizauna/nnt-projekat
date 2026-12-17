## Ponavljanje 1 – verzija B (soft delete), 17.12.2026 14:07:08

| Član | Istorija pre (uplate/dolasci/rez.) | DELETE | GET /clanovi/{id} posle | Istorija posle (menadžer) | Vraćanje | GET posle vraćanja |
|---|---|---|---|---|---|---|
| Una Žiža | 0/0/0 | 204 NoContent | 404 NotFound | 0/0/0 | 204 NoContent | 200 OK |
| Marko Marković | 3/10/0 | 204 NoContent | 404 NotFound | 3/10/0 | 204 NoContent | 200 OK |
| Jelena Jovanović | 2/5/2 | 204 NoContent | 404 NotFound | 2/5/2 | 204 NoContent | 200 OK |
| Nikola Nikolić | 1/2/1 | 204 NoContent | 404 NotFound | 1/2/1 | 204 NoContent | 200 OK |
| Ivana Ilić | 4/20/1 | 204 NoContent | 404 NotFound | 4/20/1 | 204 NoContent | 200 OK |

- Joga, slobodnih mesta: pre brisanja **0**, posle brisanja **2**
- Ponovni upis Ivane kao novog člana (isti email i kartica): **500 InternalServerError** (vraćanje stare Ivane je u tabeli iznad, urađeno POSLE ovog upisa)

| Stanje baze | Pre | Posle brisanja |
|---|---|---|
| Redova u tabeli Clanovi | 10 | 10 |
| od toga obrisanih (IsDeleted) | 0 | 5 |
| Uplata | 18 | 18 |
| Dolazaka | 55 | 55 |
| Rezervacija (svih) | 7 | 7 |
| Aktivnih rezervacija | 7 | 4 |


## Ponavljanje 2 – verzija B (soft delete), 17.12.2026 14:07:09

| Član | Istorija pre (uplate/dolasci/rez.) | DELETE | GET /clanovi/{id} posle | Istorija posle (menadžer) | Vraćanje | GET posle vraćanja |
|---|---|---|---|---|---|---|
| Una Žiža | 0/0/0 | 204 NoContent | 404 NotFound | 0/0/0 | 204 NoContent | 200 OK |
| Marko Marković | 3/10/0 | 204 NoContent | 404 NotFound | 3/10/0 | 204 NoContent | 200 OK |
| Jelena Jovanović | 2/5/2 | 204 NoContent | 404 NotFound | 2/5/2 | 204 NoContent | 200 OK |
| Nikola Nikolić | 1/2/1 | 204 NoContent | 404 NotFound | 1/2/1 | 204 NoContent | 200 OK |
| Ivana Ilić | 4/20/1 | 204 NoContent | 404 NotFound | 4/20/1 | 204 NoContent | 200 OK |

- Joga, slobodnih mesta: pre brisanja **0**, posle brisanja **2**
- Ponovni upis Ivane kao novog člana (isti email i kartica): **500 InternalServerError** (vraćanje stare Ivane je u tabeli iznad, urađeno POSLE ovog upisa)

| Stanje baze | Pre | Posle brisanja |
|---|---|---|
| Redova u tabeli Clanovi | 10 | 10 |
| od toga obrisanih (IsDeleted) | 0 | 5 |
| Uplata | 18 | 18 |
| Dolazaka | 55 | 55 |
| Rezervacija (svih) | 7 | 7 |
| Aktivnih rezervacija | 7 | 4 |


## Ponavljanje 3 – verzija B (soft delete), 17.12.2026 14:07:10

| Član | Istorija pre (uplate/dolasci/rez.) | DELETE | GET /clanovi/{id} posle | Istorija posle (menadžer) | Vraćanje | GET posle vraćanja |
|---|---|---|---|---|---|---|
| Una Žiža | 0/0/0 | 204 NoContent | 404 NotFound | 0/0/0 | 204 NoContent | 200 OK |
| Marko Marković | 3/10/0 | 204 NoContent | 404 NotFound | 3/10/0 | 204 NoContent | 200 OK |
| Jelena Jovanović | 2/5/2 | 204 NoContent | 404 NotFound | 2/5/2 | 204 NoContent | 200 OK |
| Nikola Nikolić | 1/2/1 | 204 NoContent | 404 NotFound | 1/2/1 | 204 NoContent | 200 OK |
| Ivana Ilić | 4/20/1 | 204 NoContent | 404 NotFound | 4/20/1 | 204 NoContent | 200 OK |

- Joga, slobodnih mesta: pre brisanja **0**, posle brisanja **2**
- Ponovni upis Ivane kao novog člana (isti email i kartica): **500 InternalServerError** (vraćanje stare Ivane je u tabeli iznad, urađeno POSLE ovog upisa)

| Stanje baze | Pre | Posle brisanja |
|---|---|---|
| Redova u tabeli Clanovi | 10 | 10 |
| od toga obrisanih (IsDeleted) | 0 | 5 |
| Uplata | 18 | 18 |
| Dolazaka | 55 | 55 |
| Rezervacija (svih) | 7 | 7 |
| Aktivnih rezervacija | 7 | 4 |


