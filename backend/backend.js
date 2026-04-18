const express = require('express');
const mysql = require('mysql');
const cors = require('cors');
const multer = require('multer');

const app = express();
app.use(cors());
app.use(express.json());
app.use(express.static('kepek'));

const storage = multer.diskStorage({
  destination: (req, file, cb) => cb(null, 'kepek'),
  filename: (req, file, cb) => {
    const ts = Date.now();
    cb(null, `photo${ts}_${file.originalname}`);
  }
});

const upload = multer({ storage });
app.post('/kepfeltoltes', upload.single('kep'), (req, res) => {
  res.json({ fajlnev: req.file.filename });
  console.log(req.file.filename);
});


const connection = mysql.createConnection({
  host: 'localhost',
  user: 'root',
  password: '',
  database: 'konyvtar'
});

connection.connect();

// KÖNYV LISTA 
app.get('/konyv', (req, res) => {
  connection.query(`
    SELECT konyv.*
    FROM konyv    
  `, (err, rows) => {
    if (err) return res.status(500).send("Hiba");
    res.send(rows);
  });
});

// KÖNYVEK LISTA (JOIN)
app.get('/konyvek', (req, res) => {
  connection.query(`
    SELECT konyv.*, kategoria_nev
    FROM konyv
    INNER JOIN kategoria ON konyv.kategoria_id = kategoria.kategoria_id
  `, (err, rows) => {
    if (err) return res.status(500).send("Hiba");
    res.send(rows);
  });
});


// KATEGÓRIÁK
app.get('/kategoriak', (req, res) => {
  connection.query('SELECT * FROM kategoria ORDER BY kategoria_nev',
    (err, rows) => {
      if (err) return res.status(500).send("Hiba");
      res.send(rows);
    });
});

// KERESÉS
app.post('/konyvKereses', (req, res) => {
  const keresett = req.body.keresett;
  const like = `%${keresett}%`;
  const szam = Number(keresett);

  let sql = `
    SELECT konyv.*, kategoria_nev
    FROM konyv
    INNER JOIN kategoria ON konyv.kategoria_id = kategoria.kategoria_id
    WHERE konyv_cim LIKE ?
    OR szerzo LIKE ?
    OR leiras LIKE ?
    OR kategoria_nev LIKE ?
  `;

  let params = [like, like, like, like];

  if (!isNaN(szam)) {
    sql += ' OR kiadas_ev = ? OR oldalszam = ? OR ar = ?';
    params.push(szam, szam, szam);
  }

  connection.query(sql, params, (err, rows) => {
    if (err) return res.status(500).send("Hiba");
    res.send(rows);
  });
});

//  ÚJ KÖNYV
app.post('/konyvFelvitel', (req, res) => {
  const { konyv_cim, szerzo, kiadas_ev, oldalszam, ar, leiras, kategoria_id } = req.body;

  connection.query(`
    INSERT INTO konyv VALUES (null,?,?,?,?,?,?,?)
  `, [konyv_cim, szerzo, kiadas_ev, oldalszam, ar, leiras, kategoria_id],
    (err) => {
      if (err) return res.status(500).send("Hiba");
      res.send("Sikeres felvitel");
    });
});


//  MÓDOSÍTÁS
app.put('/konyvModosit', (req, res) => {
  const { konyv_id, konyv_cim, szerzo, kiadas_ev, oldalszam, ar, leiras, kategoria_id } = req.body;

  connection.query(`
    UPDATE konyv SET
    konyv_cim=?, szerzo=?, kiadas_ev=?, oldalszam=?, ar=?, leiras=?, kategoria_id=?
    WHERE konyv_id=?
  `, [konyv_cim, szerzo, kiadas_ev, oldalszam, ar, leiras, kategoria_id, konyv_id],
    (err) => {
      if (err) return res.status(500).send("Hiba");
      res.send("Sikeres módosítás");
    });
});


//  TÖRLÉS
app.delete('/konyvTorles', (req, res) => {
  const { konyv_id } = req.body;

  connection.query('DELETE FROM konyv WHERE konyv_id=?', [konyv_id],
    (err) => {
      if (err) return res.status(500).send("Hiba");
      res.send("Sikeres törlés");
    });
});


//  KATEGÓRIA
app.post('/kategoriaFelvitel', (req, res) => {
  connection.query('INSERT INTO kategoria VALUES (null,?)',
    [req.body.kategoria_nev],
    (err) => {
      if (err) return res.status(500).send("Hiba");
      res.send("Sikeres felvitel");
    });
});
//  MÓDOSÍTÁS
app.put('/kategoriaModosit', (req, res) => {
  const { kategoria_id, kategoria_nev } = req.body;

  connection.query(`
    UPDATE kategoria SET
    kategoria_nev=?
    WHERE kategoria_id=?
  `, [ kategoria_nev,kategoria_id],
    (err) => {
      if (err) return res.status(500).send("Hiba");
      res.send("Sikeres módosítás");
    });
});

//  KATEGÓRIA TÖRLÉS
app.delete('/kategoriaTorles', (req, res) => {
  connection.query('DELETE FROM kategoria WHERE kategoria_id=?',
    [req.body.kategoria_id],
    (err) => {
      if (err) return res.status(500).send("Hiba");
      res.send("Sikeres törlés");
    });
});



app.listen(3000, () => console.log("Backend fut: http://localhost:3000"));
