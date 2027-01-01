export default function Coast() {
  return (
    <svg
      className="coast"
      aria-hidden="true"
      viewBox="0 0 700 600"
      preserveAspectRatio="none"
    >
      <defs>
        <linearGradient id="sky" x2="0" y2="1">
          <stop stopColor="#104846" />
          <stop offset=".39" stopColor="#45968c" />
          <stop offset=".68" stopColor="#fbd8a3" />
        </linearGradient>
        <linearGradient id="water" x2="0" y2="1">
          <stop stopColor="#71b5a4" />
          <stop offset="1" stopColor="#104846" />
        </linearGradient>
        <linearGradient id="beam">
          <stop stopColor="#fff7bf" stopOpacity="0" />
          <stop offset="1" stopColor="#fff7bf" stopOpacity=".78" />
        </linearGradient>
        <radialGradient id="halo">
          <stop stopColor="#ffe4a0" stopOpacity=".7" />
          <stop offset="1" stopColor="#ffdb90" stopOpacity="0" />
        </radialGradient>
        <path
          id="pine"
          d="M0 0l-9 32 5-3-11 24 8-4-14 27h42L7 49l8 4L4 29l5 3Z"
        />
      </defs>
      <path fill="url(#sky)" d="M0 0h700v600H0z" />
      {Array.from({ length: 47 }, (_, i) => (
        <circle
          key={i}
          cx={(i * 157) % 700}
          cy={14 + ((i * i * 31) % 195)}
          r={(i % 4) * 0.4 + 0.45}
          fill="#fffbcd"
          opacity=".65"
        />
      ))}
      <circle cx="204" cy="332" r="202" fill="url(#halo)" />
      <circle cx="204" cy="332" r="81" fill="#ffe5ab" />
      <path
        fill="#86a896"
        d="M0 300l58 28 51 9 62 40 99 21 122-60 79-12 229-93v200H0Z"
      />
      <path fill="#488a80" d="M0 343l94 12 56 33 92 23 146-35 312-91v142H0Z" />
      <path fill="url(#water)" d="M0 403h700v197H0z" />
      {Array.from({ length: 97 }, (_, i) => (
        <path
          key={i}
          stroke={i % 3 ? "#ffe5ae" : "#bcf6df"}
          opacity={i % 3 ? ".58" : ".33"}
          strokeWidth={1 + (i % 3)}
          d={
            "M" +
            (i % 3 ? 112 + ((i * 47) % 155) : (i * 89) % 700) +
            " " +
            (406 + ((i * 37) % 193)) +
            "h" +
            (9 + ((i * 13) % 62))
          }
        />
      ))}
      <path d="M475 166L0 65v186l475-76Z" fill="url(#beam)" />
      <g fill="none" stroke="#154340" strokeWidth="4" strokeLinecap="round">
        <path d="M227 204q13-2 20 7 4-12 16-15M282 244q9 0 14 7 4-9 12-10M166 175q9 0 14 6 3-8 11-10" />
      </g>
      <path fill="#27716b" d="M700 280L521 374 263 435h437Z" />
      <g fill="#1c5753">
        {Array.from({ length: 21 }, (_, i) => (
          <use
            key={i}
            href="#pine"
            transform={
              "translate(" +
              (507 + 10 * i) +
              " " +
              (325 - i * 4 - ((i * i) % 31)) +
              ") scale(1 1.4)"
            }
          />
        ))}
      </g>
      <path fill="#fff0cc" d="M459 201h53l21 162h-96Z" />
      <path fill="#c95339" d="M453 244h65l5 39h-75Z" />
      <path fill="#11433f" opacity=".33" d="M489 201h23l21 162h-43Z" />
      <path fill="#123c3b" d="M450 192h70v13h-70zM462 191v-37h46v37Z" />
      <path fill="#ffdc7d" d="M467 159h36v28h-36z" />
      <circle cx="481" cy="170" r="60" fill="url(#halo)" />
      <path
        stroke="#123c3b"
        strokeWidth="4"
        fill="#123c3b"
        d="M485 119v17l-30 17h60l-30-17M485 154v37M444 194v-13h17m48 0h17v13"
      />
      <path
        fill="#103e3c"
        d="M471 218h9v16h-9zM466 300h12v20h-12zM510 318h74v43h-74z"
      />
      <path fill="#ce6342" d="M500 319l19-23h51l24 23Z" />
      <path fill="#ffda7b" d="M527 329h12v14h-12zm25 0h12v14h-12Z" />
      <path
        fill="#164e4a"
        d="M700 306l-87 44-171-5-65 31-17 49-48 27 388 34Z"
      />
      <path
        fill="#0a3736"
        d="M700 314l-112 60-91-10-64 43-31 61-88 39-29 39L97 600h603Z"
      />
      <path fill="#0a3736" d="M0 405l89 68 74 24 13 31 70 72H0Z" />
      <g fill="#092f30">
        {[0, 36, 80, 123, 566, 614, 677].map((x, i) => (
          <use
            key={x}
            href="#pine"
            transform={
              "translate(" +
              x +
              " " +
              [266, 327, 382, 431, 390, 319, 211][i] +
              ") scale(" +
              [3, 2.5, 2, 1.6, 3, 3.9, 5.3][i] +
              ")"
            }
          />
        ))}
      </g>
    </svg>
  );
}
