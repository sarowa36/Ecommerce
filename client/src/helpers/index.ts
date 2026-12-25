export function createRandomNumber(): number {
  return Math.floor(10000000 + Math.random() * 90000000)
}

export function dateToDateTimeString(date: Date | string): string {
  const d = date instanceof Date ? date : new Date(date)
  if (Number.isNaN(d.getTime())) return ''
  return d.toLocaleString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}

export function enumToKeyArray<T extends Record<string, string | number>>(e: T): Array<T[keyof T]> {
  return Object.keys(e)
    .filter((k) => Number.isNaN(Number(k)))
    .map((k) => e[k as keyof T])
}
