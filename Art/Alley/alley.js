import * as T from "three";
import { GLTFLoader } from "three/examples/jsm/loaders/GLTFLoader.js";
import { GLTFExporter } from "three/examples/jsm/exporters/GLTFExporter.js";
import { mergeGeometries } from "three/examples/jsm/utils/BufferGeometryUtils.js";
const $ = (s) => document.querySelector(s),
  scene = new T.Scene(),
  camera = new T.PerspectiveCamera(48, 9 / 16, 0.055, 200),
  render = new T.WebGLRenderer({
    canvas: $("canvas"),
    antialias: true,
    preserveDrawingBuffer: true,
  });
const { sin, cos, PI, abs, min, max } = Math,
  V = (...a) => new T.Vector3(...a);
let seed = 55,
  rand = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
const pick = (a) => a[Math.floor(rand() * a.length)];
render.shadowMap.enabled = true;
render.shadowMap.type = T.PCFSoftShadowMap;
scene.background = new T.Color(0x57bcfa);
scene.fog = new T.FogExp2(0xffedda, 0.0135);
const sun = new T.DirectionalLight(0xffeabb, 2.52);
sun.castShadow = true;
sun.shadow.mapSize.set(2048, 2048);
Object.assign(sun.shadow.camera, {
  left: -12,
  right: 12,
  bottom: -14,
  top: 14,
  near: 0.1,
  far: 65,
});
sun.shadow.normalBias = 0.012;
sun.shadow.bias = -0.0002;
sun.shadow.radius = 3;
scene.add(sun, sun.target, new T.HemisphereLight(0xdce9ff, 0xffd0b1, 1.95));
const fill = new T.DirectionalLight(0xffeee0, 0.87);
fill.position.set(-5, 5, 4);
scene.add(fill);
function place(p, o, x = 0, y = 0, z = 0) {
  p.add(o);
  o.position.set(x, y, z);
  return o;
}
function group(p, name, ...xyz) {
  let o = place(p, new T.Group(), ...xyz);
  o.name = name;
  return o;
}
const street = group(scene, "Tehran • 60m"),
  load = new T.TextureLoader();
const texture = async (src) => {
  let t = await load.loadAsync(src);
  t.colorSpace = T.SRGBColorSpace;
  t.anisotropy = 8;
  return t;
};
const [atlas, sky, gltf] = await Promise.all([
  texture("ATLAS"),
  texture("SKY"),
  new GLTFLoader().loadAsync("ALI"),
]);
const backdrop = place(
  scene,
  new T.Mesh(
    new T.PlaneGeometry(114, 57),
    new T.MeshBasicMaterial({ map: sky, fog: false }),
  ),
  -14.5,
  17.4,
  -110,
);
backdrop.name = "Alborz • painted horizon";
let ali = gltf.scene;
scene.add(ali);
ali.rotation.y = PI;
ali.traverse((o) => {
  if (o.isMesh) {
    o.castShadow = o.receiveShadow = true;
    o.frustumCulled = false;
    if (o.material.map) o.material.map.anisotropy = 8;
  }
});
const mix = new T.AnimationMixer(ali);
mix.clipAction(gltf.animations[0]).play();
const plain = new T.MeshStandardMaterial({
    vertexColors: true,
    side: T.DoubleSide,
    roughness: 0.72,
  }),
  paint = plain.clone(),
  leaf = plain.clone();
paint.map = atlas;
paint.bumpMap = atlas;
paint.bumpScale = 0.002;
const wind = { value: 0 };
leaf.onBeforeCompile = (shader) => {
  shader.uniforms.time = wind;
  shader.vertexShader =
    "uniform float time;\n" +
    shader.vertexShader.replace(
      "#include <begin_vertex>",
      "#include <begin_vertex>\ntransformed.x +=.034*sin(position.z*1.7+time*1.85+position.x)*smoothstep(2.,5.,position.y);transformed.y+=.019*sin(time*2.7+position.z+position.x*4.);",
    );
};
let g, bins;
function start(parent, name, ...at) {
  g = group(parent, name, ...at);
  bins = [[], [], []];
  return g;
}
function finish() {
  for (let i = 0; i < 3; i++) {
    if (!bins[i].length) continue;
    let geo = mergeGeometries(bins[i]);
    let m = place(g, new T.Mesh(geo, [plain, paint, leaf][i]));
    m.name = g.name + [" trim", " masonry", " canopy"][i];
    m.castShadow = m.receiveShadow = true;
  }
  return g;
}
function add(geo, c, x, y, z, rx = 0, ry = 0, rz = 0, tile = -1, shade = 0) {
  let b = geo.index
    ? geo
    : geo.setIndex(
        Array.from({ length: geo.attributes.position.count }, (_, i) => i),
      );
  if (rx || ry || rz)
    b.applyMatrix4(
      new T.Matrix4().makeRotationFromEuler(new T.Euler(rx, ry, rz)),
    );
  b.translate(x, y, z);
  let { position: p, uv } = b.attributes,
    k = new T.Color(c),
    a = new Float32Array(p.count * 3);
  for (let i = 0; i < p.count; i++) {
    let intensity = shade ? 1 - shade * Math.max(0, 1 - p.getY(i) / 2) : 1;
    a.set([k.r * intensity, k.g * intensity, k.b * intensity], i * 3);
    if (tile >= 0)
      uv.setXY(
        i,
        (tile % 2) * 0.5 + 0.003 + uv.getX(i) * 0.494,
        (tile < 2 ? 0.5 : 0) + 0.003 + uv.getY(i) * 0.494,
      );
  }
  b.setAttribute("color", new T.BufferAttribute(a, 3));
  bins[tile == -2 ? 2 : tile >= 0 ? 1 : 0].push(b);
}
function box(c, x, y, z, w, h, d, t = -1, shade = 0) {
  add(new T.BoxGeometry(w, h, d), c, x, y, z, 0, 0, 0, t, shade);
}
function ball(c, x, y, z, w, h, d, n = 9) {
  add(new T.SphereGeometry(1, n, n === 5 ? 3 : 5).scale(w, h, d), c, x, y, z);
}
function pipe(c, w, ...pts) {
  let curve = new T.CatmullRomCurve3(pts.map((a) => V(...a)));
  add(new T.TubeGeometry(curve, pts.length * 4, w, 6, false), c, 0, 0, 0);
}
function cylinder(c, x, y, z, t, b, h, n = 12) {
  add(new T.CylinderGeometry(t, b, h, n), c, x, y, z);
}
const blue = 0x068d94,
  brass = 0xc99343,
  cream = 0xffe0b0,
  iron = 0x344454,
  white = 0xfff8e9;
start(street, "Paving • limestone");
for (let i = -2; i < 26; i++)
  for (let j = -1; j < 2; j++)
    box(
      pick([0xe6e1e3, 0xf2eeed, 0xece3de]),
      j * 2.8,
      -0.055,
      1.4 - i * 2.8,
      2.8,
      0.11,
      2.8,
      1,
    );
for (let s of [-1, 1])
  for (let i = -4; i < 69; i++) {
    box(0xc8b7a5, s * 2.79, 0.061, -i, 0.48, 0.12, 0.996, 1);
    box(0x705e50, s * 2.506, 0.001, -i, 0.047, 0.005, 1);
    if (i % 5 == 1)
      for (let k = 0; k < 8; k++)
        box(iron, s * 2.39, 0.003, -i + k * 0.045, 0.18, 0.005, 0.025);
  }
finish();
function gate(x, c, w = 2.65) {
  box(0x59412c, x, 1.49, 0.045, w + 0.18, 2.99, 0.16);
  box(c, x, 1.48, 0.15, w, 2.75, 0.09, 2);
  for (let s of [-1, 1]) {
    let a = x + s * (w / 2 + 0.155);
    box(0xe4b883, a, 1.55, 0.137, 0.24, 3.04, 0.41, -1, 0.37);
    for (let l = 0; l < 19; l++)
      box(0xbf8856, a, 0.25 + l * 0.14, 0.143, 0.244, 0.009, 0.415);
    box(cream, a, 0.29, 0.198, 0.32, 0.4, 0.45);
    box(cream, a, 2.86, 0.19, 0.32, 0.13, 0.48);
    box(0x154c50, x + s * 0.016, 1.45, 0.21, 0.023, 2.69, 0.041);
    add(
      new T.TorusGeometry(0.062, 0.014, 7, 18),
      brass,
      x + s * 0.157,
      1.35,
      0.245,
    );
    ball(brass, x + s * 0.157, 1.412, 0.24, 0.026, 0.032, 0.04);
  }
  box(0xab6843, x, 3.01, 0.22, w + 0.71, 0.1, 0.51);
  box(cream, x, 3.12, 0.19, w + 0.86, 0.142, 0.69);
  box(0x9d5437, x, 3.215, 0.21, w + 0.93, 0.061, 0.74);
  box(0xedc799, x, 0.096, 0.33, w + 0.35, 0.19, 0.56, 1);
}
function windowFrame(x, y, kind) {
  box(0x533d33, x, y, 0.054, 1.69, 1.97, 0.18);
  if (kind) box(0xffffff, x, y, 0.154, 1.59, 1.9, 0.05, 3);
  else {
    box(0x285365, x, y, 0.17, 1.5, 1.76, 0.04);
    for (let i = -2; i <= 2; i++)
      box(blue, x + i * 0.363, y, 0.21, 0.052, 1.87, 0.083);
    for (let h of [-0.9, 0.31, 0.89])
      box(blue, x, y + h, 0.217, 1.54, 0.064, 0.083);
    for (let i = -3; i <= 3; i++)
      box(iron, x + i * 0.2, y - 0.26, 0.32, 0.019, 1.22, 0.025);
    for (let h of [-0.85, 0.29]) box(iron, x, y + h, 0.32, 1.55, 0.033, 0.047);
  }
  box(cream, x, y - 0.997, 0.216, 1.92, 0.133, 0.53, 1);
  box(cream, x, y + 1.01, 0.16, 1.86, 0.121, 0.46);
}
function cooler(x, y) {
  for (let s of [-1, 1])
    box(iron, x + s * 0.42, y + 0.22, -0.58, 0.063, 0.45, 0.08);
  box(0x87acae, x, y + 0.83, -0.64, 1.18, 1.06, 1.11);
  box(0xe4f2e8, x, y + 1.38, -0.64, 1.27, 0.1, 1.19);
  box(0x334651, x, y + 0.83, -0.077, 0.99, 0.83, 0.03);
  for (let side of [-1, 1]) {
    box(0x34576a, x + side * 0.594, y + 0.82, -0.64, 0.025, 0.83, 0.88);
    for (let i = 0; i < 10; i++)
      box(
        0x91b6bd,
        x + side * 0.616,
        y + 0.44 + i * 0.085,
        -0.64,
        0.029,
        0.042,
        0.91,
      );
  }
  for (let i = 0; i < 10; i++)
    box(0x97bec0, x, y + 0.44 + i * 0.085, -0.04, 1, 0.038, 0.06);
  for (let s of [-1, 0, 1])
    box(0xccdddd, x + s * 0.49, y + 0.83, -0.024, 0.037, 0.93, 0.062);
}
function utilities(x) {
  pipe(
    0x697077,
    0.041,
    [x, 0.14, 0.19],
    [x, 2.37, 0.19],
    [x, 3.78, 0.19],
    [x, 3.93, 0.02],
  );
  for (let y of [0.5, 1.81, 3.36]) box(iron, x, y, 0.206, 0.161, 0.048, 0.12);
  box(0xa6a499, x + 0.24, 1.55, 0.188, 0.37, 0.53, 0.224);
  box(iron, x + 0.24, 1.65, 0.304, 0.243, 0.124, 0.022);
  for (let j = 0; j < 4; j++)
    box(iron, x + 0.24, 1.36 + j * 0.037, 0.302, 0.23, 0.012, 0.02);
}
function foliage(x, y, z, w, h, c, windy = false) {
  let b = new T.BufferGeometry();
  b.setAttribute(
    "position",
    new T.Float32BufferAttribute(
      [
        0,
        0,
        0,
        -w,
        h * 0.46,
        0.018,
        0,
        h * 0.53,
        0.057,
        w,
        h * 0.46,
        0.018,
        0,
        h,
        0,
      ],
      3,
    ),
  );
  b.setIndex([0, 2, 1, 1, 2, 4, 0, 3, 2, 2, 3, 4]);
  b.setAttribute(
    "uv",
    new T.Float32BufferAttribute([0.5, 0, 0, 0.5, 0.5, 0.5, 1, 0.5, 0.5, 1], 2),
  );
  b.computeVertexNormals();
  add(b, c, x, y, z, rand() * 2.9, rand() * 6.28, rand() * 5, windy ? -2 : -1);
}
start(new T.Group(), "Geranium • terracotta");
cylinder(0xb75629, 0, 0.162, 0, 0.207, 0.142, 0.32, 22);
cylinder(0xe27f46, 0, 0.32, 0, 0.227, 0.221, 0.067, 22);
cylinder(0x482919, 0, 0.356, 0, 0.212, 0.212, 0.012, 22);
for (let i = 0; i < 36; i++) {
  let a = i * 2.4,
    x = 0.166 * sin(a),
    z = 0.166 * cos(a);
  foliage(
    x,
    0.46 + rand() * 0.112,
    z,
    0.077,
    0.156,
    pick([0x619c22, 0x437928, 0x89b438]),
  );
  if (i < 8) {
    let y = 0.63 + rand() * 0.21;
    pipe(0x4c841b, 0.008, [0, 0.36, 0], [x, y, z]);
    for (let j = 0; j < 5; j++) {
      let b = j * 2.4;
      ball(
        pick([0xed1421, 0xed262f, 0xff352a, 0xc50022]),
        x + 0.052 * sin(b),
        y + 0.029 * cos(2 * b),
        z + 0.052 * cos(b),
        0.052,
        0.049,
        0.052,
        5,
      );
    }
  }
}
const pot = finish();
function flower(parent, x, y, z, k) {
  let m = place(parent, pot.clone(), x, y, z);
  m.scale.setScalar(k);
  m.rotation.y = rand() * 6;
}
for (let s of [-1, 1]) {
  for (let j = 0; j < 9; j++) {
    let h = [4, 4.03, 3.74, 4.21, 6.62, 3.52, 5.83, 4.08, 6.5][
        (j + (s > 0 ? 2 : 0)) % 9
      ],
      k = (j * 3 + s + 1) % 5;
    let p = start(
      street,
      "House " + s + " • " + j,
      s * (3.02 + rand() * 0.22),
      0,
      -j * 8,
    );
    p.rotation.y = (-s * PI) / 2;
    let tint = pick([0xffedd7, 0xf8e8d8, 0xf7ddbd, 0xfffaf0, 0xf4eee4]);
    box(0xc29976, 0, h / 2, -1.69, 8.03, h, 3.22);
    let rows = Math.round(h / 1.82);
    for (let i = 0; i < 4; i++)
      for (let l = 0; l < rows; l++)
        box(
          tint,
          i * 2 - 3,
          ((l + 0.5) * h) / rows,
          -0.053,
          2.001,
          h / rows,
          0.124,
          0,
          0.48,
        );
    for (let i = 0; i < 10; i++)
      box(0xb19a88, i * 0.8 - 3.6, 0.36, 0.065, 0.793, 0.49, 0.155, 1, 0.33);
    for (let y of [h - 0.19, h]) box(cream, 0, y, 0.098, 8.05, 0.092, 0.23);
    box(0xc5794e, 0, h + 0.067, 0.07, 8.08, 0.063, 0.39);
    let orient = j === 1 ? -s : j === 0 ? s : k % 2 ? -1 : 1;
    if (k !== 3 || j === 1)
      gate(
        -orient * 1.69,
        pick([0xc3ffff, 0xc6f4f3, 0x74e9ff, 0xfffdcd, 0xffffff]),
      );
    windowFrame(orient * 1.41, 1.966, k !== 1);
    if (k === 3 && j !== 1) windowFrame(-1.69, 1.96, false);
    if (h > 5.5) {
      for (let a of [-2.4, 0, 2.4]) windowFrame(a, 4.69, k % 2);
      box(cream, 0, 3.58, 0.39, 5.91, 0.158, 0.9);
      for (let a = -2.9; a < 3; a += 0.21)
        box(iron, a, 4.11, 0.84, 0.026, 0.93, 0.026);
      box(iron, 0, 4.55, 0.84, 5.97, 0.054, 0.06);
    }
    if (j % 3 !== 2) cooler(s * 2.13, h);
    utilities(-3.7);
    if (j % 2 === 0) {
      box(blue, orient * 3, 2.19, 0.12, 0.43, 0.29, 0.17);
      for (let n = 0; n < 3; n++)
        box(
          cream,
          orient * 3 + (n - 1) * 0.087,
          2.19,
          0.209,
          0.029,
          0.094,
          0.01,
        );
    }
    finish();
    if ((j + s + 2) % 4 !== 2) flower(p, orient * 1.28, 1.037, 0.381, 0.96);
    if ((j + s + 1) % 3 === 1) flower(p, 3.28, 0.127, 0.507, 1.23);
    if (h > 5.5) flower(p, -1, 3.68, 0.64, 1);
  }
}
for (let j of [0, 1, 3, 4, 6, 9, 10]) {
  let s = j % 2 ? 1 : -1,
    z = -[1, 8, 0, 20, 28, 0, 39, 0, 0, 50, 59][j] + (j === 0 ? 2.45 : 0);
  start(street, "Plane tree " + j, s * 2.68, 0, z);
  let bark = 0x775039;
  cylinder(0x754833, 0, 0.115, 0, 0.279, 0.257, 0.23);
  pipe(
    bark,
    0.118,
    [0, 0.14, 0],
    [0.04, 1.58, 0],
    [-0.12 * s, 2.77, 0.16],
    [-0.66 * s, 4.24, 0.16],
  );
  for (let l = 0; l < 8; l++) {
    let a = l * 2.4,
      x = -s * ((j == 0 ? 1.3 : 0.52) + cos(a) * 0.79),
      y = 3.74 + rand() * 1.4,
      b = sin(a) * 1.51;
    pipe(
      bark,
      0.044,
      [-0.09 * s, 2.57 + l * 0.148, 0.12],
      [x * 0.65, y - 0.55, b * 0.62],
      [x, y, b],
    );
    for (let m = 0; m < 7; m++) {
      let X = x + rand() * 1.25 - 0.62,
        Y = y + rand() * 0.91 - 0.47,
        Z = b + rand() * 1.38 - 0.69;
      pipe(0x74532c, 0.012, [x, y, b], [X, Y, Z]);
      for (let n = 0; n < 27; n++)
        foliage(
          X + rand() * 0.56 - 0.28,
          Y + rand() * 0.45 - 0.24,
          Z + rand() * 0.58 - 0.29,
          0.069 + rand() * 0.042,
          0.18 + rand() * 0.115,
          pick([
            0x52952a, 0x92b22b, 0x477520, 0xa5c438, 0x82a72b, 0x4b8128,
            0x365d18,
          ]),
          true,
        );
    }
  }
  finish();
}
start(street, "Overhanging grapevine");
for (let s of [-1, 1])
  for (let site of [0, 14, 32, 55]) {
    let z = -site - 2.8;
    pipe(
      0x67452a,
      0.042,
      [s * 3.13, 3.61, z - 2],
      [s * 2.24, 3.92, z],
      [s * 1.21, 4.14, z + 0.85],
    );
    for (let i = 0; i < 13; i++) {
      let x = s * (1 + rand() * 1.43),
        h = 3.63 + rand() * 0.65,
        b = z + rand() * 2.9 - 1.1;
      pipe(0x614224, 0.014, [s * 2.24, 3.92, z], [x, h, b]);
      for (let n = 0; n < 26; n++)
        foliage(
          x + rand() * 0.6 - 0.3,
          h + rand() * 0.36 - 0.18,
          b + rand() * 0.6 - 0.3,
          0.094,
          0.226,
          pick([0x6da320, 0xace339, 0x538419, 0x93bd25]),
          true,
        );
    }
  }
finish();
start(street, "Street lamps and overhead services");
for (let i = 0; i < 6; i++) {
  let z = -i * 12 - 3,
    x = 2.61;
  cylinder(0x76706a, x, 2.87, z, 0.062, 0.105, 5.74);
  box(iron, x, 5.35, z, 1.06, 0.075, 0.09);
  pipe(iron, 0.041, [x, 3.54, z], [x - 0.22, 4.19, z], [x - 1.42, 4.42, z]);
  ball(iron, x - 1.42, 4.399, z, 0.31, 0.091, 0.153);
  ball(white, x - 1.42, 4.353, z, 0.253, 0.073, 0.127);
  for (let k = 0; k < 3; k++) {
    let w = x - 0.42 + k * 0.39;
    cylinder(white, w, 5.46, z, 0.044, 0.055, 0.167);
    pipe(
      0x33262b,
      0.013,
      [w, 5.54, z],
      [w - 0.13, 4.87 + k * 0.13, z - 6],
      [w, 5.54, z - 12],
    );
  }
  pipe(0x2d2330, 0.014, [x, 5.2, z], [0, 4.414, z - 1], [-3.4, 5.16, z - 2]);
}
finish();
start(street, "Courtyard wall", 0, 0, -68);
for (let i = -1; i <= 1; i++)
  for (let j = 0; j < 2; j++)
    box(white, i * 2.7, j * 1.9 + 0.95, 0, 2.7, 1.9, 0.26, 0);
gate(0, 0xffffff);
finish();
plain.onBeforeCompile = paint.onBeforeCompile = (shader) => {
  shader.vertexShader =
    "varying vec3 wp;\n" +
    shader.vertexShader.replace(
      "#include <begin_vertex>",
      "#include <begin_vertex>\nwp=(modelMatrix*vec4(position,1.)).xyz;",
    );
  shader.fragmentShader =
    "varying vec3 wp;\n" +
    shader.fragmentShader.replace(
      "#include <color_fragment>",
      `#include <color_fragment>
float edge=smoothstep(1.95,3.0,abs(wp.x))*(1.-smoothstep(.0,.69,wp.y));
float grain=fract(52.982*fract(dot(floor(wp*210.),vec3(.06711,.00584,.0291))));
diffuseColor.rgb*=(1.-.49*edge)*(.958+.084*grain);
`,
    );
};
const tokens = group(scene, "Reward trail");
start(new T.Group(), "Coin");
add(new T.CylinderGeometry(0.139, 0.139, 0.043, 28), 0xffb400, 0, 0, 0, PI / 2);
add(new T.TorusGeometry(0.124, 0.014, 7, 30), 0xffe164, 0, 0, 0.024);
let star = new T.Shape();
for (let i = 0; i < 10; i++) {
  let a = (i * PI) / 5,
    l = i % 2 ? 0.052 : 0.104;
  star[i ? "lineTo" : "moveTo"](sin(a) * l, cos(a) * l);
}
add(
  new T.ExtrudeGeometry(star, {
    depth: 0.014,
    bevelSize: 0.004,
    bevelThickness: 0.004,
    bevelSegments: 2,
  }),
  0xffe274,
  0,
  0,
  0.024,
);
const token = finish();
for (let i = 0; i < 5; i++)
  place(tokens, token.clone(), 1.26, 0.83, -i * 1.29 - 1.36);
flower(tokens, -0.48, 0, -10.5, 1.15);
function shadow(parent, x, y, z, w, h) {
  let m = new T.Mesh(
    new T.PlaneGeometry(w, h),
    new T.ShaderMaterial({
      transparent: true,
      depthWrite: false,
      vertexShader:
        "varying vec2 v;void main(){v=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.);}",
      fragmentShader:
        "varying vec2 v;void main(){gl_FragColor=vec4(.14,.08,.05,.46*exp(-15.*dot(v-.5,v-.5)));}",
    }),
  );
  m.rotation.x = -PI / 2;
  return place(parent, m, x, y, z);
}
let contact = shadow(scene, 0, 0.009, 0, 1.24, 0.74);
shadow(tokens, -0.48, 0.009, -10.5, 1.35, 0.76);
let distance = 0,
  time = 0,
  playing = false,
  offset = 0,
  yaw = 0,
  mode = 0;
let low = false;
function resize() {
  let w = $("main").clientWidth,
    h = $("main").clientHeight;
  render.setSize(w, h, false);
  render.setPixelRatio(low ? min(1, 430 / w) : min(2, 880 / w));
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
}
resize();
window.onresize = resize;
function draw() {
  wind.value = time;
  let z = -distance;
  let lane =
    offset + 1.33 * Math.exp(-((((distance % 16) - 10.5) / 2.75) ** 2));
  ali.position.set(min(1.65, lane), 0, z);
  contact.position.x = ali.position.x;
  contact.position.z = z;
  mix.setTime(distance / 1.8 + 0.122);
  sun.position.set(7, 15, z - 9);
  sun.target.position.set(0, 0, z - 6);
  camera.position.set(ali.position.x * 0.66, 2.18, z + 4.67);
  camera.rotation.order = "YXZ";
  camera.rotation.set(-0.076, yaw, 0);
  if (mode === 1) {
    camera.position.set(offset, 1.64, z + 2);
    camera.rotation.x = -0.028;
  }
  if (mode === 2) {
    camera.position.set(-1.77, 1.45, z + 2.99);
    camera.lookAt(offset, 1.01, z - 0.2);
  }
  backdrop.position.z = camera.position.z - 110;
  ali.visible = contact.visible = mode !== 1;
  tokens.visible = mode === 0;
  tokens.position.z = -Math.floor(distance / 16) * 16;
  tokens.children.forEach((c, i) => {
    if (i < 5) {
      c.rotation.y = 0.28 * sin(time * 2 + i);
      c.position.y = 0.79 + 0.045 * sin(i + time * 3);
      c.visible = z - tokens.position.z - c.position.z > -0.2;
    }
  });
  $("input").value = distance;
  $("#meter").textContent =
    String(Math.floor(distance)).padStart(2, "0") + " / 60 m";
  render.render(scene, camera);
}
function play(v) {
  playing = v;
  $("#play").textContent = playing ? "Ⅱ" : "▶";
  if (distance >= 60 && v) distance = 0;
}
$("#quality").onclick = () => {
  low = !low;
  $("#quality").textContent = low ? "Lite" : "HD";
  sun.shadow.map?.dispose();
  sun.shadow.map = null;
  sun.shadow.mapSize.setScalar(low ? 1024 : 2048);
  resize();
};
$("#play").onclick = () => play(!playing);
$("input").oninput = (e) => {
  play(false);
  distance = +e.target.value;
};
$("#view").onclick = () => {
  mode = (mode + 1) % 3;
  yaw = offset = 0;
  $("#view").textContent = ["Chase", "Explore", "Angle"][mode];
};
$("#reset").onclick = () => {
  play(false);
  distance = offset = mode = yaw = 0;
  $("#view").textContent = "Chase";
};
$("canvas").onpointercancel = () => (drag = null);
let drag;
$("canvas").onpointerdown = (e) => {
  drag = [e.clientX, e.clientY, yaw, distance];
  e.target.setPointerCapture(e.pointerId);
};
$("canvas").onpointermove = (e) => {
  if (!drag) return;
  if (mode != 2)
    yaw = max(-1.38, min(1.38, drag[2] + (e.clientX - drag[0]) * 0.004));
  if (abs(e.clientY - drag[1]) > 5) {
    play(false);
    distance = max(0, min(60, drag[3] + (drag[1] - e.clientY) * 0.036));
  }
};
$("canvas").onpointerup = () => (drag = null);
window.onkeydown = (e) => {
  if (e.code === "Space" && e.target.tagName !== "BUTTON") {
    e.preventDefault();
    play(!playing);
  }
  if (e.key === "ArrowLeft" || e.key === "ArrowRight")
    offset = max(
      -1.38,
      min(1.38, offset + (e.key === "ArrowLeft" ? -1 : 1) * 0.69),
    );
};
let prev = 0;
function loop(now) {
  let dt = min(0.08, (now - prev) / 1000);
  prev = now;
  if (playing) {
    distance = min(60, distance + dt * 1.8);
    if (distance >= 60) play(false);
  }
  time += dt;
  draw();
  requestAnimationFrame(loop);
}
window.frameAt = (d, m = 0, y = 0) => {
  distance = d;
  mode = m;
  yaw = y;
  time = d / 1.8;
  draw();
  return render.info.render.triangles;
};
window.exportStreet = async () => {
  let b = await new GLTFExporter().parseAsync(street, { binary: true });
  return new Promise((ok) => {
    let reader = new FileReader();
    reader.onload = () => ok(reader.result.split(",")[1]);
    reader.readAsDataURL(new Blob([b]));
  });
};
$("#loading").remove();
draw();
if (location.hash !== "#frame") requestAnimationFrame(loop);
