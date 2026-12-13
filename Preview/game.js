const T = THREE,
  $ = (s) => document.getElementById(s),
  pi = Math.PI,
  { sin, cos, abs, min, max } = Math,
  V = (...a) => new T.Vector3(...a),
  scene = new T.Scene(),
  cam = new T.PerspectiveCamera(54, 1, 0.08, 108),
  r = new T.WebGLRenderer({
    canvas: document.querySelector("canvas"),
    antialias: true,
  });
function resize() {
  let w = $("box").clientWidth,
    h = $("box").clientHeight;
  r.setPixelRatio(min(1.7, 850 / w));
  r.setSize(w, h, false);
  cam.aspect = w / h;
  cam.fov =
    (2 *
      Math.atan(Math.tan((27 * pi) / 180) * max(1, 0.52 / cam.aspect)) *
      180) /
    pi;
  cam.updateProjectionMatrix();
}
resize();
window.onresize = resize;
r.shadowMap.enabled = true;
r.shadowMap.type = T.PCFSoftShadowMap;
scene.background = new T.Color(0xffeed7);
scene.fog = new T.FogExp2(0xffeed7, 0.031);
let sun = new T.DirectionalLight(0xffdfb5, 2.32);
sun.position.set(-7, 12, -5);
sun.castShadow = true;
sun.shadow.mapSize.set(1024, 1024);
Object.assign(sun.shadow.camera, {
  left: -10,
  right: 10,
  top: 15,
  bottom: -10,
  far: 45,
});
sun.shadow.normalBias = 0.023;
sun.shadow.bias = -0.00035;
scene.add(sun, new T.HemisphereLight(0xfffaff, 0xffdcc4, 1.94));
let fill = new T.DirectionalLight(0xfff5df, 1.04);
fill.position.set(3, 3, 5);
scene.add(fill);
let seed = 211,
  rand = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
const geo = {},
  mat = {},
  white = 0xfff4de,
  ink = 0x251a2d,
  skin = 0xe88a50,
  navy = 0x24345e,
  red = 0xe82524,
  orange = 0xff6206,
  teal = 0x058c90,
  hair = 0x351b17,
  gold = 0xffae08;
function put(p, o, x = 0, y = 0, z = 0) {
  p.add(o);
  o.position.set(x, y, z);
  return o;
}
function group(p, ...a) {
  return put(p, new T.Group(), ...a);
}
function mesh(p, g, c, ...a) {
  let m = put(
    p,
    new T.Mesh(
      g,
      (mat[c] ??= new T.MeshStandardMaterial({
        color: c,
        roughness: 0.78,
        side: T.DoubleSide,
      })),
    ),
    ...a,
  );
  m.castShadow = m.receiveShadow = true;
  return m;
}
function ball(p, c, x, y, z, w, h = w, d = w, n = 12) {
  let m = mesh(
    p,
    (geo[n] ??= new T.SphereGeometry(1, n, Math.ceil(n * 0.7))),
    c,
    x,
    y,
    z,
  );
  m.scale.set(w, h, d);
  return m;
}
function box(p, c, x, y, z, w, h, d) {
  let m = mesh(p, (geo.b ??= new T.BoxGeometry()), c, x, y, z);
  m.scale.set(w, h, d);
  return m;
}
function tube(p, c, points, width, n = 8) {
  let path = new T.CatmullRomCurve3(points.map((q) => V(...q))),
    g = new T.TubeGeometry(path, points.length * 2, 1, n, false),
    v = g.attributes.position;
  for (let i = 0; i < v.count; i++) {
    let t = Math.floor(i / (n + 1)) / (points.length * 2),
      o = path.getPointAt(t),
      k = t * (width.length - 1),
      a = Math.floor(k),
      f = k - a;
    let u = V()
      .fromBufferAttribute(v, i)
      .sub(o)
      .multiplyScalar(width[a] * (1 - f) + (width[a + 1] || 0) * f)
      .add(o);
    v.setXYZ(i, u.x, u.y, u.z);
  }
  g.computeVertexNormals();
  return mesh(p, g, c);
}
function lathe(p, c, rows, x = 0, y = 0, z = 0, n = 20) {
  return mesh(
    p,
    new T.LatheGeometry(
      rows.map((a) => new T.Vector2(...a)),
      n,
    ),
    c,
    x,
    y,
    z,
  );
}
// Merge rigid surfaces per joint, retaining pivot transforms and vertex colours.
const merged = new T.MeshStandardMaterial({
  vertexColors: true,
  side: T.DoubleSide,
  roughness: 0.82,
});
function bake(p) {
  let pos = [],
    norm = [],
    col = [],
    idx = [];
  for (let m of [...p.children]) {
    if (!m.isMesh) continue;
    m.updateMatrix();
    let g = m.geometry.clone().applyMatrix4(m.matrix),
      k = pos.length / 3;
    pos.push(...g.attributes.position.array);
    norm.push(...g.attributes.normal.array);
    for (let i = 0; i < g.attributes.position.count; i++)
      col.push(...m.material.color.toArray());
    for (let j of g.index.array) idx.push(k + j);
    p.remove(m);
  }
  let g = new T.BufferGeometry();
  for (let [n, a] of Object.entries({
    position: pos,
    normal: norm,
    color: col,
  }))
    g.setAttribute(n, new T.Float32BufferAttribute(a, 3));
  g.setIndex(idx);
  let m = put(p, new T.Mesh(g, merged));
  m.castShadow = m.receiveShadow = true;
  return p;
}
function person(mom = false) {
  let root = group(scene),
    body = group(root, 0, 0.82),
    head = group(body, 0, 0.86),
    limbs = [];
  root.name = mom ? "Mum" : "Ali";
  body.name = "Spine";
  head.name = "Head";
  let cloth = mom ? 0x183958 : orange;
  lathe(body, cloth, [
    [0, -0.055],
    [0.25, -0.055],
    [0.26, -0.02],
    [0.224, 0.12],
    [0.238, 0.38],
    [0.21, 0.45],
    [0.105, 0.52],
    [0, 0.52],
  ]).scale.z = 0.76;
  ball(body, skin, 0, 0.54, 0, 0.105, 0.17, 0.1);
  ball(body, navy, 0, -0.046, 0, 0.222, 0.135, 0.16);
  ball(head, skin, 0, 0.019, 0, 0.39, 0.39, 0.35, 28);
  ball(head, skin, 0, -0.083, 0.091, 0.35, 0.263, 0.297, 26);
  ball(head, 0xf1814a, 0, -0.079, 0.383, 0.058, 0.044, 0.047);
  tube(
    head,
    0x76281b,
    [
      [-0.128, -0.154, 0.359],
      [-0.05, -0.18, 0.366],
      [0.056, -0.175, 0.365],
      [0.137, -0.132, 0.358],
    ],
    [0.005, 0.011, 0.009, 0.004],
  );
  let eyes = [];
  for (let s of [-1, 1]) {
    ball(head, skin, s * 0.369, -0.059, 0, 0.082, 0.106, 0.056);
    ball(head, 0xc45c37, s * 0.39, -0.06, 0.044, 0.036, 0.055, 0.01);
    let eye = group(head, s * 0.144, 0.018, 0.323);
    eyes.push(eye);
    eye.name = "Eye" + s;
    eye.rotation.y = s * 0.34;
    ball(eye, white, 0, 0, 0, 0.102, 0.127, 0.046, 20);
    ball(eye, 0x5b2817, -s * 0.008, 0, 0.031, 0.071, 0.091, 0.035, 18);
    ball(eye, ink, -s * 0.008, 0, 0.05, 0.052, 0.07, 0.022);
    ball(eye, 0xffffff, -0.022, 0.032, 0.073, 0.018);
    bake(eye);
    tube(
      head,
      hair,
      [
        [s * 0.048, 0.149, 0.335],
        [s * 0.165, 0.191, 0.29],
        [s * 0.253, 0.142, 0.25],
      ],
      [0.018, 0.032, 0.008],
    );
    let leg = group(root, s * 0.124, 0.8, 0),
      shin = group(leg, 0, -0.334, 0),
      arm = group(body, s * 0.223, 0.41, 0),
      elbow = group(arm, 0, -0.263, 0);
    limbs.push({ s, leg, shin, arm, elbow });
    leg.name = "Thigh" + s;
    shin.name = "Shin" + s;
    arm.name = "Arm" + s;
    elbow.name = "Forearm" + s;
    ball(leg, navy, 0, -0.145, 0, 0.121, 0.257, 0.131);
    ball(shin, navy, 0, -0.105, 0, 0.111, 0.221, 0.12);
    ball(shin, 0x192644, 0, -0.267, 0, 0.095, 0.056, 0.104);
    ball(shin, white, 0, -0.407, 0.055, 0.127, 0.057, 0.199);
    ball(shin, red, 0, -0.353, 0.04, 0.122, 0.098, 0.18);
    ball(shin, white, 0, -0.372, 0.174, 0.104, 0.05, 0.075);
    for (let i = 0; i < 3; i++)
      ball(
        shin,
        white,
        0,
        -0.265 - i * 0.013,
        0.061 + i * 0.036,
        0.083,
        0.012,
        0.014,
      );
    ball(arm, skin, 0, -0.188, 0, 0.076, 0.157, 0.074);
    ball(arm, cloth, 0, -0.067, 0, 0.112, 0.156, 0.121);
    ball(elbow, skin, 0, -0.098, 0, 0.073, 0.161, 0.076);
    ball(elbow, skin, 0, -0.239, 0, 0.083, 0.097, 0.083);
    ball(elbow, skin, -s * 0.05, -0.23, 0.057, 0.042, 0.058, 0.041);
    for (let q of [leg, shin, arm, elbow]) bake(q);
  }
  ball(head, hair, 0, 0.12, -0.082, 0.418, 0.41, 0.38, 24);
  if (!mom) {
    for (let i = 0; i < 24; i++) {
      let a = i * 2.4,
        h = (i / 24) * 0.68 - 0.16,
        d = Math.sqrt(max(0.05, 1 - ((h - 0.12) / 0.43) ** 2)),
        x = sin(a) * d,
        z = cos(a) * d;
      if (z > 0.22 && h < 0.29) continue;
      let pts = [
        [x * 0.26, h - 0.09, z * 0.25 - 0.08],
        [x * 0.36, h + 0.035, z * 0.35 - 0.08],
        [x * 0.435 + 0.07 * cos(a), h + 0.12, z * 0.43 - 0.1],
        [x * 0.48 + 0.14 * cos(a), h + 0.108 + rand() * 0.07, z * 0.475 - 0.13],
      ];
      tube(
        head,
        [0x412119, 0x321a18, 0x52281a][i % 3],
        pts,
        [0.11, 0.141, 0.083, 0.002],
        10,
      );
    }
    tube(
      head,
      hair,
      [
        [0.16, 0.41, 0.15],
        [0, 0.376, 0.3],
        [-0.125, 0.3, 0.331],
        [-0.25, 0.182, 0.301],
      ],
      [0.08, 0.116, 0.084, 0.002],
    );
  } else {
    ball(head, 0x0a8787, 0, 0.089, -0.138, 0.473, 0.51, 0.442, 24);
    for (let s of [-1, 1])
      tube(
        head,
        teal,
        [
          [0, 0.46, 0.12],
          [s * 0.31, 0.31, 0.173],
          [s * 0.388, -0.044, 0.15],
          [s * 0.24, -0.36, 0.213],
          [0, -0.48, 0.247],
        ],
        [0.11, 0.102, 0.077, 0.089, 0.056],
      );
    lathe(body, cloth, [
      [0, -0.64],
      [0.41, -0.64],
      [0.25, 0.14],
      [0, 0.15],
    ]).scale.z = 0.77;
    ball(body, white, 0, -0.19, 0.224, 0.24, 0.374, 0.07);
    for (let j = 0; j < 52; j++) {
      let a = j * 2.4,
        y = rand() * 0.7 - 0.62;
      ball(
        body,
        j % 2 ? red : gold,
        sin(a) * (0.29 - y * 0.2),
        y,
        cos(a) * (0.29 - y * 0.2) * 0.77,
        0.028,
      );
    }
    root.scale.setScalar(1.18);
  }
  bake(head);
  bake(body);
  return { root, head, body, limbs, eyes };
}
let kid = person(),
  mum = person(true);
const inset = new T.Scene(),
  lens = new T.PerspectiveCamera(42, 1, 0.1, 9),
  face = mum.head.clone();
face.position.set(0, 0, 0);
inset.add(face, new T.HemisphereLight(0xfffaff, 0xffccb9, 2.1));
let key = new T.DirectionalLight(0xffedd9, 2);
key.position.set(2, 3, 4);
inset.add(key);
inset.background = new T.Color(0xffd26c);
lens.position.z = 1.69;
let alerting = false;
function pose(o, t, running, jump, slide) {
  let f = sin(t),
    q = running ? 1 : 0;
  o.body.position.y = 0.82 + (q ? abs(f) * 0.074 : 0.009 * sin(t));
  o.body.rotation.x = q * 0.16;
  o.body.rotation.y = f * q * 0.14;
  o.head.rotation.z = 0.045 * sin(t * 0.5);
  for (let e of o.eyes) e.scale.y = t % 9 < 0.24 ? 0.08 : 1;
  for (let { s, leg, shin, arm, elbow } of o.limbs) {
    let v = f * s;
    leg.rotation.x = jump ? s * 0.83 : q * (v * 0.88 + 0.21);
    shin.rotation.x = jump ? -1 : q * (-0.48 + 0.45 * v);
    arm.rotation.z = s * (q ? 0.22 : 0.35);
    arm.rotation.x = jump ? -s * 1.1 : q * (-v * 0.92 - 0.48);
    elbow.rotation.x = q ? 1.31 : 0.24;
    if (slide) {
      leg.rotation.x = 1.38;
      shin.rotation.x = -0.19;
      arm.rotation.x = -1.1;
      o.body.rotation.x = -0.62;
    }
  }
}
function pot(p) {
  lathe(p, 0xb64c28, [
    [0, 0],
    [0.235, 0],
    [0.33, 0.435],
    [0.37, 0.45],
    [0.37, 0.535],
    [0, 0.54],
  ]);
  for (let i = 0; i < 14; i++) {
    let a = i * 2.4,
      x = 0.29 * sin(a),
      z = 0.29 * cos(a);
    ball(
      p,
      i % 2 ? 0x418331 : 0x79a72e,
      x,
      0.59 + rand() * 0.16,
      z,
      0.175,
      0.094,
      0.14,
      7,
    ).rotation.z = x * 2;
    if (i % 2) {
      let y = 0.85 + rand() * 0.26;
      box(p, 0x538535, x * 0.72, 0.8, z * 0.72, 0.025, 0.51, 0.025);
      ball(p, 0xee1931, x * 0.72, y, z * 0.72, 0.144, 0.123, 0.14, 8);
      ball(
        p,
        0xff4352,
        x * 0.72 + 0.06,
        y + 0.06,
        z * 0.72,
        0.09,
        0.08,
        0.08,
        6,
      );
    }
  }
}
function prop(fn) {
  let p = new T.Group();
  fn(p);
  return bake(p);
}
let assets = {
  pot: prop(pot),
  ball: prop((p) => {
    ball(p, white, 0, 0.37, 0, 0.37, 0.37, 0.37, 22);
    for (let i = 0; i < 14; i++) {
      let y = 1 - (i + 0.5) / 7,
        d = Math.sqrt(1 - y * y);
      ball(
        p,
        ink,
        0.289 * sin(i * 2.4) * d,
        0.37 + y * 0.289,
        0.289 * cos(i * 2.4) * d,
        0.118,
        0.118,
        0.118,
        7,
      );
    }
  }),
  books: prop((p) => {
    for (let i = 0; i < 5; i++) {
      let c = [navy, red, teal, gold, navy][i];
      for (let j of [-1, 0, 1])
        box(
          p,
          j ? c : white,
          0,
          0.09 + i * 0.18 + j * 0.077,
          0,
          j ? 1.12 : 1.04,
          j ? 0.025 : 0.135,
          0.66,
        ).rotation.y = sin(i * 4) * 0.21;
    }
  }),
  tray: prop((p) => {
    lathe(p, 0xbc7120, [
      [0, 0],
      [0.54, 0.06],
      [0.59, 0.18],
      [0, 0.15],
    ]);
    for (let s of [-1, 1]) {
      lathe(
        p,
        white,
        [
          [0, 0],
          [0.11, 0],
          [0.166, 0.35],
          [0, 0.35],
        ],
        0.25 * s,
        0.15,
      );
      ball(p, 0x84381a, 0.25 * s, 0.504, 0, 0.15, 0.008, 0.15);
    }
  }),
  laundry: prop((p) => {
    for (let s of [-1, 1]) box(p, 0x794025, s * 3.48, 1.6, 0, 0.09, 3.2, 0.09);
    box(p, ink, 0, 3, 0, 7, 0.035, 0.035);
    for (let i = -2; i <= 2; i++) {
      let c = [gold, teal, 0xee6453, white, teal][i + 2];
      box(p, c, i * 1.35, 2.1, 0, 1.28, 1.88, 0.085);
      box(p, white, i * 1.35, 1.35, 0.05, 1.28, 0.074, 0.02);
    }
  }),
  coin: prop((p) => {
    ball(p, gold, 0, 0, 0, 0.305, 0.305, 0.067, 20);
    mesh(p, new T.TorusGeometry(0.261, 0.031, 6, 24), 0xffde55, 0, 0, 0.046);
    for (let i = 0; i < 8; i++) {
      let a = (i * pi) / 4;
      ball(
        p,
        0xffeb80,
        0.106 * sin(a),
        0.106 * cos(a),
        0.074,
        0.042,
        0.083,
        0.024,
        7,
      ).rotation.z = -a;
    }
  }),
  shield: prop((p) => {
    ball(p, white, 0, 0, 0, 0.48, 0.384, 0.168);
    for (let s of [-1, 1])
      for (let t of [-1, 1]) ball(p, white, s * 0.338, t * 0.258, 0, 0.112);
    ball(p, teal, 0, 0, 0.158, 0.22, 0.228, 0.061);
    box(p, white, 0, 0, 0.226, 0.27, 0.078, 0.028);
    box(p, white, 0, 0, 0.226, 0.078, 0.27, 0.028);
  }),
  magnet: prop((p) => {
    mesh(p, new T.TorusGeometry(0.268, 0.112, 10, 20, pi), red).rotation.z = pi;
    for (let s of [-1, 1]) {
      box(p, red, s * 0.27, 0.138, 0, 0.216, 0.31, 0.215);
      box(p, white, s * 0.27, 0.35, 0, 0.216, 0.123, 0.215);
    }
  }),
  slipper: prop((p) => {
    ball(p, 0x144ebd, 0, 0, 0, 0.27, 0.071, 0.6, 22);
    ball(p, 0x478dea, 0, 0.042, 0, 0.254, 0.05, 0.577, 22);
    for (let i = 0; i < 6; i++)
      tube(
        p,
        red,
        [
          [-0.247, 0.05, -0.28 + i * 0.047],
          [-0.186, 0.235, -0.28 + i * 0.047],
          [0, 0.278, -0.28 + i * 0.047],
          [0.186, 0.235, -0.28 + i * 0.047],
          [0.247, 0.05, -0.28 + i * 0.047],
        ],
        [0.036, 0.037, 0.036, 0.037, 0.036],
      );
  }),
};
function clone(p, name, ...args) {
  return put(p, assets[name].clone(), ...args);
}
function gate(p, x, z, c) {
  box(p, 0x643e34, x, 1.65, z, 3.45, 3.47, 0.18);
  for (let s of [-1, 1]) {
    let h = x + s * 0.79;
    box(p, c, h, 1.62, z + 0.132, 1.555, 3.23, 0.134);
    for (let y of [0.23, 2.34, 3.04])
      box(p, 0x55c4b8, h, y, z + 0.23, 1.49, 0.065, 0.044);
    for (let i = -2; i <= 2; i++) {
      box(p, c, h + i * 0.279, 1.26, z + 0.222, 0.066, 2.07, 0.08);
      box(
        p,
        white,
        h + i * 0.277,
        2.69,
        z + 0.231,
        0.03,
        0.69,
        0.038,
      ).rotation.z = 0.39;
    }
    ball(p, gold, x + 0.155 * s, 1.41, z + 0.262, 0.067);
  }
  box(p, white, x, 3.44, z, 3.85, 0.159, 0.64);
}
function bricks(p, w, h, z) {
  for (let j = 0; j < h; j++) {
    for (let i = 0; i < w; i++) {
      let c = [0xeab579, 0xe5a56b, 0xf0c48d, 0xd99054, 0xf7cb98][
        Math.floor(rand() * 5)
      ];
      box(
        p,
        c,
        (i - w / 2 + 0.5 + (j % 2) * 0.5) * 0.622,
        j * 0.236 + 0.11,
        z,
        0.608,
        0.224,
        0.15,
      );
    }
  }
}
function tree(p, x, z) {
  tube(
    p,
    0x73432a,
    [
      [x, 0, z],
      [x + 0.09, 2, z],
      [x - 0.3, 3.9, z],
      [x + 0.45, 5, z],
    ],
    [0.186, 0.152, 0.108, 0.042],
  );
  for (let i = 0; i < 26; i++) {
    let a = i * 2.4;
    ball(
      p,
      [0x54862c, 0x88af2b, 0xc0c833, 0x377b3f][i % 4],
      x + sin(a) * rand() * 2.38,
      4.2 + rand() * 2.12,
      z + cos(a) * 1.6,
      0.59 + rand() * 0.52,
      0.55 + rand() * 0.58,
      0.86,
      6,
    );
  }
}
let road = group(scene),
  home = group(scene),
  sky = group(scene);
function street(k) {
  let g = new T.Group();
  box(g, 0x988577, 0, -0.116, 0, 10, 0.16, 12);
  for (let j = 0; j < 8; j++)
    for (let i = -4; i <= 4; i++)
      box(
        g,
        [0xe0c2a2, 0xe5c7a6, 0xedd3b6, 0xe8cbae][Math.floor(rand() * 4)],
        i,
        -0.044,
        j * 1.5 - 5.25,
        0.991,
        0.09,
        1.487,
      );
  for (let s of [-1, 1]) {
    let p = group(g, s * 4.52, 0, 0);
    p.rotation.y = (-s * pi) / 2;
    let v = k + (s + 1),
      c = [teal, 0x187181, 0x24639a, 0x168276, 0x9c4940, teal][v],
      h = 4.2 + (v % 3) * 1.18;
    box(p, 0xd0915c, 0, h * 0.5, -1, 12, h, 1.96);
    bricks(p, 19, 16, 0);
    for (let i = 0; i < 12; i++)
      box(p, 0xb7a69a, i - 5.5, 0.09, 0.33, 0.978, 0.19, 0.76);
    for (let y of [0.46, 3.71, h])
      box(p, 0xf1cf99, 0, y, 0.048, 12, 0.162, 0.29);
    gate(p, -2, 0.14, c);
    for (let x of [1, 3.68]) {
      box(p, white, x, 2, 0.126, 1.87, 1.92, 0.166);
      box(p, 0x244762, x, 2, 0.215, 1.63, 1.69, 0.062);
      for (let i = -1; i <= 1; i++)
        box(p, c, x + i * 0.62, 2, 0.28, 0.071, 1.776, 0.088);
      box(p, c, x, 2.36, 0.28, 1.78, 0.084, 0.093);
      box(p, white, x, 1, 0.22, 2.06, 0.118, 0.51);
      if (v % 2 || x === 1)
        clone(p, "pot", x, 1.06, 0.487).scale.setScalar(0.54);
    }
    box(p, 0x795044, -4.76, 2.61, 0.26, 0.085, 5.25, 0.085);
    box(p, 0x91bfc4, 2, h + 0.65, -0.78, 1.39, 1.23, 1.32);
    for (let i = 0; i < 6; i++)
      box(p, 0x384d62, 2, h + 0.26 + i * 0.145, -0.079, 1.1, 0.07, 0.07);
    if (v % 2 === 0) tree(p, 4.81, 0.59);
    if (v % 3 === 0)
      tube(
        p,
        ink,
        [
          [-5, 5, 0.3],
          [-1, 4.24, 4.51],
          [3, 5, 8.84],
        ],
        [0.018, 0.016, 0.018],
        4,
      );
    bake(p);
  }
  return bake(g);
}
merged.onBeforeCompile = (shader) => {
  shader.vertexShader =
    "varying vec3 localPos;\n" +
    shader.vertexShader.replace(
      "#include <begin_vertex>",
      "#include <begin_vertex>\n localPos=position;",
    );
  shader.fragmentShader =
    "varying vec3 localPos;\n" +
    shader.fragmentShader.replace(
      "#include <color_fragment>",
      `#include <color_fragment>
float grain = fract(52.982 * fract(dot(floor(localPos*165.0), vec3(.06711,.00584,.0291))));
diffuseColor.rgb *= 0.94 + grain*.12;
`,
    );
};
let sections = Array.from({ length: 4 }, (_, i) => street(i));
for (let i = 0; i < 7; i++)
  put(road, sections[i % 4].clone(), 0, 0, 6 - i * 12);
// A distant painted skyline beyond the recycled street
let backdrop = document.createElement("canvas");
backdrop.width = 1536;
backdrop.height = 1024;
let ctx = backdrop.getContext("2d"),
  grad = ctx.createLinearGradient(0, 40, 0, 660);
grad.addColorStop(0, "#31bafa");
grad.addColorStop(0.85, "#d7f0ff");
grad.addColorStop(1, "#ffeed7");
ctx.fillStyle = grad;
ctx.fillRect(0, 0, 1536, 1024);
for (let i = 0; i < 100; i++) {
  ctx.fillStyle = "#fffc";
  ctx.beginPath();
  ctx.ellipse(
    770 + sin(i) * 400 + rand() * 120,
    180 + sin(i * 4) * 55,
    rand() * 60 + 22,
    rand() * 12 + 5,
    0,
    0,
    7,
  );
  ctx.fill();
}
for (let i = 0; i < 3; i++) {
  for (let j = 0; j < 1536; j++) {
    let h =
      338 +
      i * 83 +
      abs(j - 745) * 0.14 +
      sin(j * 0.025) * 32 +
      sin(j * 0.089) * 10 +
      rand() * 8;
    ctx.fillStyle = ["#7eafda", "#97bcd6", "#b7ccda"][i];
    ctx.fillRect(j, h, 1, 680 - h);
    if (i === 0) {
      ctx.fillStyle = "#f6fbff";
      ctx.fillRect(j, h, 1, max(0, 389 - h + sin(j * 0.2) * 9));
    }
  }
}
ctx.fillStyle = "#7294a8";
ctx.fillRect(837, 387, 5, 220);
ctx.fillRect(839, 300, 1.5, 124);
ctx.beginPath();
ctx.ellipse(840, 398, 13, 19, 0, 0, 7);
ctx.fill();
for (let i = 0; i < 670; i++) {
  ctx.fillStyle = ["#e2d5cb", "#b4c6ce", "#f4e3c9"][i % 3];
  ctx.fillRect(1536 * rand(), 540 + i * 0.2 + rand() * 40, 8 + rand() * 27, 78);
}
let tex = new T.CanvasTexture(backdrop);
tex.colorSpace = T.SRGBColorSpace;
put(
  sky,
  new T.Mesh(
    new T.PlaneGeometry(125, 82),
    new T.MeshBasicMaterial({ map: tex, fog: false }),
  ),
  0,
  7,
  -78,
);
box(home, 0xd5a576, 0, -0.112, 0, 24, 0.2, 24);
for (let x = -6; x <= 6; x++)
  for (let z = -6; z < 6; z++)
    box(
      home,
      (x + z) % 2 ? 0xf1c799 : 0xe9bb8c,
      x,
      -0.044,
      z,
      0.987,
      0.09,
      0.987,
    );
bricks(home, 28, 23, -6);
gate(home, 0, -5.7, teal);
for (let s of [-1, 1]) {
  tree(home, s * 3.05, -2.62);
  for (let i = 0; i < 3; i++)
    clone(home, "pot", s * (1.72 + i * 0.496), 0.03, -0.74 - i * 1.17);
  box(home, teal, s * 3.88, 2.22, -5.78, 2.16, 3.6, 0.2);
  for (let i = -2; i <= 2; i++)
    box(home, white, s * 3.88 + i * 0.35, 2.22, -5.54, 0.053, 3.56, 0.13);
}
for (let [c, y, w] of [
  [teal, 0.16, 2.16],
  [white, 0.266, 2.19],
  [0x00bcd1, 0.304, 2.058],
])
  ball(home, c, 0, y, -2.78, w, 0.043, w * 0.64, 42);
for (let i = 0; i < 9; i++)
  ball(
    home,
    white,
    sin(i * 3) * 1.59,
    0.35,
    -2.7 + cos(i * 4) * 0.61,
    0.19,
    0.008,
    0.023,
  );
bake(home);
let football = clone(home, "ball", 0.718, 0, 0.22);
function blob(p) {
  let m = ball(p, 0x301e1a, 0, 0.016, 0, 0.48, 0.012, 0.274);
  m.material = new T.MeshBasicMaterial({
    color: 0x321727,
    transparent: true,
    opacity: 0.32,
  });
  m.castShadow = false;
  return m;
}
let shadow = blob(scene);
const fa = (n) => String(n).replace(/\d/g, (d) => "۰۱۲۳۴۵۶۷۸۹"[d]);
let audio = {},
  muted = false;
for (let n in clips) {
  audio[n] = new Audio(clips[n]);
  audio[n].volume = n === "chase" ? 0.19 : 0.45;
}
audio.chase.loop = true;
function snd(n) {
  if (muted || !audio[n]) return;
  audio[n].currentTime = 0;
  audio[n].play().catch(() => {});
}
let records = 0;
try {
  records = Number(localStorage.slip3) || 0;
} catch {}
let mode = "home",
  clock = 0,
  dist = 0,
  x = 0,
  lane = 0,
  jump = 0,
  slide = 0,
  coins = 0,
  hp = 3,
  shield = false,
  mag = 0,
  immune = 0,
  near = 0,
  items = [],
  timer = 0,
  toast = "",
  elapsed = 0,
  points = () => Math.floor(dist) * 10 + coins * 2 + near * 50;
const title = $("title"),
  score = $("score"),
  pause = $("pause"),
  bottom = $("bottom"),
  hint = $("hint");
$("sound").onclick = () => {
  muted = !muted;
  for (let a of Object.values(audio)) a.muted = muted;
  $("sound").innerText = muted ? "×" : "♫";
  if (!muted && mode === "run") audio.chase.play();
};
function msg(s, d = 1.1) {
  toast = s;
  timer = d;
}
function screen(t, btn, info, action) {
  title.innerHTML = t;
  bottom.innerHTML = "<button>" + btn + "</button><br><div>" + info + "</div>";
  bottom.querySelector("button").onclick = action;
  hint.innerHTML = "";
  pause.hidden = true;
  audio.chase.pause();
}
function menu() {
  mode = "home";
  for (let b of sparks) b.visible = false;
  home.visible = mum.root.visible = true;
  road.visible = false;
  score.innerHTML = "رکورد  <b>" + fa(records) + "</b>";
  screen(
    "دمپایی<br><strong>پرنده</strong>",
    "شروع",
    "انگشتت رو بکش یا از کلیدهای جهت استفاده کن",
    start,
  );
}
function toggle() {
  if (mode === "run") {
    mode = "pause";
    screen("مکث", "ادامه", "برای ادامه آماده‌ای؟", toggle);
  } else if (mode === "pause") {
    mode = "run";
    title.innerHTML = bottom.innerHTML = "";
    pause.hidden = false;
    audio.chase.play().catch(() => {});
  }
}
pause.onclick = toggle;
document.onvisibilitychange = () => {
  if (document.hidden && mode === "run") toggle();
};
function start() {
  mode = "run";
  home.visible = mum.root.visible = false;
  road.visible = true;
  pause.hidden = false;
  bottom.innerHTML = title.innerHTML = "";
  snd("click");
  snd("chase");
  for (let a of items) road.remove(a.m);
  items = [];
  dist = x = lane = jump = slide = coins = mag = immune = near = elapsed = 0;
  hp = 3;
  shield = false;
  msg("برای سکه‌ها برو راست  →", 2.3);
  function add(k, l, d, attack) {
    let m = clone(road, k, 2 * l, 0, -d);
    items.push({ k, l, d, m, attack });
  }
  let pattern = ["pot", "books", "tray", "ball", "laundry"];
  for (let j = 0; j < 10; j++) {
    let base = j * 78;
    let laneIndex = [0, 1, -1, 0, 1, 0, -1, 1, 0, -1][j];
    add(pattern[j % 5], laneIndex, base + 30);
    if (j > 4 && j !== 9) add("pot", laneIndex === 1 ? 0 : 1, base + 30);
    for (let i = 0; i < 6; i++)
      add("coin", laneIndex === 1 ? -1 : 1, base + 16 + i * 2.7);
    if (j > 0) add("slipper", 0, base + 61, ["bounce", "low", "high"][j % 3]);
    if (j === 0 || j === 4 || j === 7) add("shield", 0, base + 48);
    if (j === 1 || j === 5) add("magnet", 0, base + 9);
    for (let i = 0; i < 4; i++) add("coin", 0, base + 67 + i * 2);
  }
}
function end(win) {
  mode = "result";
  kid.root.visible = true;
  snd(win ? "reward" : "gameover");
  records = max(records, points());
  try {
    localStorage.slip3 = records;
  } catch {}
  screen(
    win ? "آفرین!" : "گرفتمت!",
    "دوباره",
    fa(points()) +
      " امتیاز  •  " +
      fa(coins) +
      " سکه  •  " +
      fa(Math.floor(dist)) +
      " متر",
    start,
  );
  bottom.innerHTML += '<br><button style="font-size:4cqw">خانه</button>';
  bottom.querySelector("button").onclick = start;
  bottom.lastChild.onclick = menu;
}
function move(key) {
  if (key === "Escape" || key === "p") return toggle();
  if (mode !== "run") {
    if (key === " " || key === "Enter") bottom.querySelector("button")?.click();
    return;
  }
  if (key === "ArrowLeft" || key === "ArrowRight")
    lane = max(-1, min(1, lane + (key === "ArrowLeft" ? -1 : 1)));
  if ((key === "ArrowUp" || key === " ") && !jump) {
    jump = 0.86;
    slide = 0;
    snd("jump");
  }
  if (key === "ArrowDown") {
    slide = 0.72;
    jump = 0;
    snd("whoosh");
  }
}
document.onkeydown = (e) => {
  if (!e.repeat) move(e.key);
};
let touch;
r.domElement.onpointerdown = (e) => {
  touch = [e.clientX, e.clientY];
  r.domElement.setPointerCapture(e.pointerId);
};
r.domElement.onpointerup = (e) => {
  if (!touch) return;
  let a = e.clientX - touch[0],
    b = e.clientY - touch[1];
  touch = null;
  move(
    max(abs(a), abs(b)) < 14
      ? "ArrowUp"
      : abs(a) > abs(b)
        ? a > 0
          ? "ArrowRight"
          : "ArrowLeft"
        : b > 0
          ? "ArrowDown"
          : "ArrowUp",
  );
};
let sparks = Array.from({ length: 24 }, () => {
    let m = ball(scene, 0xffd757, 0, 0, 0, 0.044, 0.086, 0.04, 5);
    m.castShadow = false;
    m.visible = false;
    return m;
  }),
  nextSpark = 0;
function burst(p) {
  for (let i = 0; i < 6; i++) {
    let b = sparks[nextSpark++ % sparks.length];
    b.visible = true;
    b.position.copy(p);
    b.life = 0.32;
    b.v = V(cos(i * 1.04) * 1.95, 2 + sin(i * 1.04) * 2, 1.8);
  }
}
function update(dt) {
  for (let b of sparks)
    if (b.visible) {
      b.life -= dt;
      b.v.y -= dt * 9;
      b.position.addScaledVector(b.v, dt);
      b.rotation.z += dt * 8;
      b.visible = b.life > 0;
    }

  elapsed += dt;
  let speed = 8 + elapsed * 0.065;
  dist += speed * dt;
  timer -= dt;
  immune -= dt;
  mag -= dt;
  x += max(-11.5 * dt, min(11.5 * dt, 2 * lane - x));
  jump = max(0, jump - dt);
  slide = max(0, slide - dt);
  let y = (jump * 4 * (0.86 - jump) * 2.1) / (0.86 * 0.86);
  for (let i = 0; i < 7; i++)
    road.children[i].position.z = ((dist + 156 - i * 12) % 84) - 66;
  let warning = "";
  alerting = false;
  for (let a of items) {
    let { m, k, l, d, attack } = a,
      h = d - dist,
      t = h / speed;
    if (k === "laundry" && t > 0 && t < 1.38) warning = "↓  سر بخور!";
    m.visible = h < 49 && h > -5 && !a.gone;
    if (!m.visible) continue;
    m.position.z = -h;
    if (attack) {
      if (t < 1.6 && !a.cued) {
        a.cued = true;
        snd("windup");
      }
      if (t > 0 && t < 1.6) alerting = true;
      if (t > 0 && t < 1.6)
        warning =
          attack === "low"
            ? "↑  بپر!"
            : attack === "high"
              ? "روی زمین بمون!"
              : t > 0.48
                ? "صبر کن…"
                : "↑  حالا بپر!";
      m.visible = t < 0.79 && t > -0.36;
      m.position.set(
        x - 1.6 * t,
        attack === "low"
          ? 0.36
          : attack === "high"
            ? 2.62
            : 0.32 + abs(sin(t * 6.54)) * 1.28,
        5 * t,
      );
      m.rotation.set(0.38, clock * 15, 0.31);
      if (t < 0.25 && !a.swish) {
        snd("whoosh");
        a.swish = true;
      }
    }
    if (["coin", "shield", "magnet"].includes(k)) {
      m.position.y = 0.99 + 0.092 * sin(clock * 4 + d);
      m.rotation.y = sin(clock * 3 + d) * 0.9;
      if (mag > 0 && k === "coin" && h < 6) {
        m.position.x = x + (l * 2 - x) * max(0, h / 6);
        m.position.y += y * (1 - max(0, h / 6));
      }
      if (
        abs(h) < 0.92 &&
        abs(x - m.position.x) < 1.02 &&
        abs(y + 0.86 - m.position.y) < 1.24
      ) {
        a.gone = true;
        if (k === "coin") burst(m.position);
        snd(k === "coin" ? "coin" : "powerup");
        if (k === "coin") coins++;
        if (k === "shield") {
          shield = true;
          msg("سپر بالش!");
        }
        if (k === "magnet") {
          mag = 8;
          msg("آهنربا!");
        }
      }
      continue;
    }
    if (h <= 0 && !a.checked) {
      a.checked = true;
      let hit = attack
        ? attack === "high"
          ? y > 0.32
          : y < 0.65
        : k === "laundry"
          ? !slide
          : abs(x - l * 2) < 0.84 &&
            y < { books: 0.92, tray: 0.54, ball: 0.75, pot: 1.04 }[k];
      if (hit && immune <= 0) {
        immune = 1.1;
        if (shield) {
          shield = false;
          snd("shield");
          msg("بالش نجاتت داد!");
        } else {
          hp--;
          snd("hit");
          msg("آخ!");
          if (!hp) {
            end(false);
            return;
          }
        }
      } else if (
        !hit &&
        ((attack && attack !== "high" && y < 1.14) ||
          (!attack &&
            k !== "laundry" &&
            abs(x - l * 2) > 0.84 &&
            abs(x - l * 2) < 1.19))
      ) {
        near++;
        snd("nearmiss");
        msg("چه نزدیک!  ۵۰+");
      }
    }
  }
  hint.innerHTML =
    warning || timer > 0 ? "<span>" + (warning || toast) + "</span>" : "";
  score.innerHTML =
    "<b>" +
    fa(coins) +
    " ●</b>　" +
    fa(points()) +
    "　" +
    (shield ? "◆ " : "") +
    (mag > 0 ? "∩ " : "") +
    '<i style="color:#ff6960;font-style:normal">' +
    "♥".repeat(hp) +
    "</i>";
  kid.root.position.set(x, y - (slide ? 0.69 : 0), 0);
  kid.root.rotation.set(0, pi + (x - lane * 2) * 0.14, (x - lane * 2) * 0.065);
  kid.root.visible = immune < 0 || sin(clock * 30) > -0.4;
  pose(kid, dist * 1.72, true, jump, slide);
  shadow.position.x = x;
  cam.position.set(0.56 * x, 3.52 + y * 0.14, 6.53);
  cam.lookAt(0.41 * x, 1.83, -4);
  if (dist >= 780) end(true);
}
function render(dt) {
  clock += dt;
  if (mode === "home") {
    kid.root.visible = true;
    kid.root.position.set(0.075, 0, 0.55);
    kid.root.rotation.set(0, -0.22, 0);
    shadow.position.set(0.075, 0.016, 0.55);
    pose(kid, clock * 2, false);
    kid.head.rotation.y = 0.23 + 0.13 * sin(clock);
    mum.root.position.set(-1.11, 0, -1.24);
    mum.root.rotation.y = 0.46;
    pose(mum, clock * 1.7, false);
    mum.limbs[1].arm.rotation.z = 1.13 + 0.25 * sin(clock * 3);
    mum.limbs[1].elbow.rotation.z = 1.32;
    cam.position.set(0.23 * sin(clock * 0.36), 1.63, 5.25);
    cam.lookAt(0, 1.485, 0);
  }
  if (mode === "run") {
    shadow.position.z = 0;
    update(dt);
  }
  r.render(scene, cam);
  if (mode === "run" && alerting) {
    let w = $("box").clientWidth,
      h = $("box").clientHeight,
      d = Math.floor(w * 0.164),
      y = Math.floor(h * 0.72);
    face.rotation.z = 0.11 * sin(clock * 11);
    r.setScissorTest(true);
    r.setScissor(12, y, d, d);
    r.setViewport(12, y, d, d);
    r.render(inset, lens);
    r.setScissorTest(false);
    r.setViewport(0, 0, w, h);
  }
}
menu();
let last = performance.now();
function loop(t) {
  let dt = min(0.08, (t - last) / 1000);
  last = t;
  render(dt);
  requestAnimationFrame(loop);
}
requestAnimationFrame(loop);
