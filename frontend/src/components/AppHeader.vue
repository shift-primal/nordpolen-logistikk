<script setup lang="ts"></script>

<template>
	<header class="border-t-4 border-b border-brand border-b-border bg-surface">
		<div
			class="flex flex-wrap items-center gap-x-4 px-4 py-2 md:flex-nowrap md:justify-between md:px-6 lg:px-8"
		>
			<RouterLink
				:to="{ name: 'dashboard' }"
				class="inline-flex min-h-11 items-center gap-2 font-semibold"
			>
				<span
					class="inline-flex size-8 items-center justify-center rounded bg-brand text-text"
				>
					<svg
						viewBox="0 0 24 24"
						class="size-5"
						fill="none"
						stroke="currentColor"
						stroke-width="2"
						stroke-linecap="round"
						aria-hidden="true"
					>
						<path d="M12 2v20M3.3 7l17.4 10M3.3 17l17.4-10" />
					</svg>
				</span>
				Nordpolen Logistikk
			</RouterLink>
			<nav aria-label="Hovedmeny" class="flex flex-wrap">
				<RouterLink
					:to="{ name: 'dashboard' }"
					class="inline-flex min-h-11 min-w-11 items-center justify-center px-3 aria-[current=page]:text-accent aria-[current=page]:underline aria-[current=page]:underline-offset-4"
				>
					Oversikt
				</RouterLink>
				<RouterLink
					:to="{ name: 'children' }"
					class="inline-flex min-h-11 min-w-11 items-center justify-center px-3 aria-[current=page]:text-accent aria-[current=page]:underline aria-[current=page]:underline-offset-4"
				>
					Barn
				</RouterLink>
				<RouterLink
					:to="{ name: 'child-new' }"
					class="inline-flex min-h-11 min-w-11 items-center justify-center px-3 aria-[current=page]:text-accent aria-[current=page]:underline aria-[current=page]:underline-offset-4"
				>
					Registrer barn
				</RouterLink>
			</nav>
		</div>
	</header>
</template>
