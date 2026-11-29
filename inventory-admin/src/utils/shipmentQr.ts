// Version 1-L QR, byte mode. Shipment references are ASCII and fit in 17 bytes.
export function shipmentQrSvg(text: string): string {
  const bytes = new TextEncoder().encode(text)
  if (bytes.length > 17 || !/^INV-PO:[1-9][0-9]*$/.test(text)) throw new Error('Invalid shipment reference')
  const bits: number[] = []
  const append = (value: number, count: number) => {
    for (let i = count - 1; i >= 0; i--) bits.push((value >>> i) & 1)
  }
  append(4, 4)
  append(bytes.length, 8)
  for (const byte of bytes) append(byte, 8)
  append(0, Math.min(4, 152 - bits.length))
  while (bits.length % 8) bits.push(0)
  const data: number[] = []
  for (let i = 0; i < bits.length; i += 8) data.push(bits.slice(i, i + 8).reduce((v, b) => v * 2 + b, 0))
  for (let i = 0; data.length < 19; i++) data.push(i % 2 ? 17 : 236)

  // Reed-Solomon error correction for the 7 parity codewords.
  const mul = (a: number, b: number) => {
    let result = 0
    for (let i = 0; i < 8; i++) {
      if (b & 1) result ^= a
      b >>>= 1
      a = (a << 1) ^ ((a & 128) ? 285 : 0)
    }
    return result
  }
  let polynomial = [1]
  let root = 1
  for (let i = 0; i < 7; i++) {
    const next = Array<number>(polynomial.length + 1).fill(0)
    polynomial.forEach((v, j) => { next[j] = next[j]! ^ v; next[j + 1] = next[j + 1]! ^ mul(v, root) })
    polynomial = next
    root = mul(root, 2)
  }
  const remainder = [...data, ...Array<number>(7).fill(0)]
  for (let i = 0; i < data.length; i++) {
    const factor = remainder[i]!
    polynomial.forEach((v, j) => { remainder[i + j] = remainder[i + j]! ^ mul(v, factor) })
  }
  const stream = [...data, ...remainder.slice(19)].flatMap(v => Array.from({length: 8}, (_, i) => (v >>> (7 - i)) & 1))

  // Reserve finder, timing and format modules before placing the payload.
  const size = 21
  const cells = Array.from({ length: size }, () => Array<number>(size).fill(-1))
  const put = (x: number, y: number, value: number) => {
    if (x >= 0 && y >= 0 && x < size && y < size) cells[y]![x] = value
  }
  for (const [cx, cy] of [[3,3],[17,3],[3,17]] as const) {
    for (let dy = -4; dy <= 4; dy++) for (let dx = -4; dx <= 4; dx++) {
      const d = Math.max(Math.abs(dx), Math.abs(dy))
      put(cx + dx, cy + dy, d !== 2 && d !== 4 ? 1 : 0)
    }
  }
  for (let i = 8; i < 13; i++) {
    put(i, 6, 1 - i % 2)
    put(6, i, 1 - i % 2)
  }
  // Format bits for error correction L and mask 0.
  const format = 0x77c4
  const bit = (i: number) => (format >>> i) & 1
  for (let i = 0; i <= 5; i++) put(8, i, bit(i))
  put(8, 7, bit(6)); put(8, 8, bit(7)); put(7, 8, bit(8))
  for (let i = 9; i < 15; i++) put(14 - i, 8, bit(i))
  for (let i = 0; i < 8; i++) put(20 - i, 8, bit(i))
  for (let i = 8; i < 15; i++) put(8, 6 + i, bit(i))
  put(8, 13, 1)

  let index = 0
  let upward = true
  for (let right = 20; right >= 1; right -= 2) {
    if (right === 6) right--
    for (let i = 0; i < size; i++) {
      const y = upward ? 20 - i : i
      for (let x = right; x >= right - 1; x--) {
        if (cells[y]![x] !== -1) continue
        put(x, y, (stream[index++] ?? 0) ^ ((x + y) % 2 === 0 ? 1 : 0))
      }
    }
    upward = !upward
  }
  if (index !== 208) throw new Error('Invalid QR layout')
  const squares = cells.flatMap((row, y) => row.map((v, x) => v === 1 ? `M${x+4} ${y+4}h1v1h-1z` : '')).join('')
  return `<svg xmlns="http://www.w3.org/2000/svg" width="290" height="290" viewBox="0 0 29 29" shape-rendering="crispEdges"><rect width="29" height="29" fill="white"/><path d="${squares}" fill="black"/></svg>`
}
