import { useEffect, useRef } from 'react'
import * as d3 from 'd3'
import type { SfahScore } from '../../api/types'

interface Props {
  initial: SfahScore
  refined?: SfahScore
}

const AXES = [
  { key: 'salt' as const, label: 'Salt', color: '#4A90D9' },
  { key: 'fat' as const, label: 'Fat', color: '#F5A623' },
  { key: 'acid' as const, label: 'Acid', color: '#7ED321' },
  { key: 'heat' as const, label: 'Heat', color: '#D0021B' },
]

export function SfahCompass({ initial, refined }: Props) {
  const svgRef = useRef<SVGSVGElement>(null)

  useEffect(() => {
    if (!svgRef.current) return
    const size = 320
    const center = size / 2
    const radius = 120
    const svg = d3.select(svgRef.current).attr('width', size).attr('height', size)
    svg.selectAll('*').remove()

    const angleSlice = (Math.PI * 2) / AXES.length

    const rScale = d3.scaleLinear().domain([0, 1]).range([0, radius])

    // Grid circles
    for (let level = 1; level <= 4; level++) {
      svg.append('circle')
        .attr('cx', center).attr('cy', center)
        .attr('r', (radius / 4) * level)
        .attr('fill', 'none').attr('stroke', '#e0e0e0').attr('stroke-width', 1)
    }

    // Axes
    AXES.forEach((axis, i) => {
      const angle = angleSlice * i - Math.PI / 2
      const x = center + radius * Math.cos(angle)
      const y = center + radius * Math.sin(angle)
      svg.append('line')
        .attr('x1', center).attr('y1', center).attr('x2', x).attr('y2', y)
        .attr('stroke', '#ccc').attr('stroke-width', 1)
      svg.append('text')
        .attr('x', center + (radius + 20) * Math.cos(angle))
        .attr('y', center + (radius + 20) * Math.sin(angle))
        .attr('text-anchor', 'middle').attr('dominant-baseline', 'middle')
        .attr('font-size', '13px').attr('font-weight', '600').attr('fill', axis.color)
        .text(axis.label)
    })

    const toPath = (score: SfahScore) =>
      AXES.map((axis, i) => {
        const angle = angleSlice * i - Math.PI / 2
        const r = rScale(score[axis.key])
        return [center + r * Math.cos(angle), center + r * Math.sin(angle)] as [number, number]
      })

    const drawArea = (score: SfahScore, opacity: number, dash?: string) => {
      const pts = toPath(score)
      svg.append('polygon')
        .attr('points', pts.map(p => p.join(',')).join(' '))
        .attr('fill', '#999').attr('fill-opacity', opacity)
        .attr('stroke', '#555').attr('stroke-width', 1.5)
        .attr('stroke-dasharray', dash ?? 'none')
    }

    drawArea(initial, 0.15, '4,3')
    if (refined) drawArea(refined, 0.35)
  }, [initial, refined])

  return (
    <div style={{ display: 'inline-block' }}>
      <svg ref={svgRef} />
      <div style={{ display: 'flex', gap: 16, justifyContent: 'center', marginTop: 8 }}>
        <span style={{ fontSize: 12, color: '#555' }}>- - Initial</span>
        {refined && <span style={{ fontSize: 12, color: '#555' }}>— Refined</span>}
      </div>
    </div>
  )
}
