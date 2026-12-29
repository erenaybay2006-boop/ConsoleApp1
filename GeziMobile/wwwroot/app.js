window.localStorageInterop = {
	getItem: key => localStorage.getItem(key),
	setItem: (key, value) => localStorage.setItem(key, value),
	removeItem: key => localStorage.removeItem(key)
};

window.setTheme = theme => {
	document.documentElement.dataset.theme = theme || "light";
};

window.printHtml = html => {
	const frame = document.createElement("iframe");
	frame.style.position = "fixed";
	frame.style.right = "0";
	frame.style.bottom = "0";
	frame.style.width = "0";
	frame.style.height = "0";
	frame.style.border = "0";
	document.body.appendChild(frame);

	const documentNode = frame.contentWindow.document;
	documentNode.open();
	documentNode.write(`<!doctype html><html lang="tr"><head><meta charset="utf-8"><title>Gezi Katılımcı Listesi</title><style>@page{margin:20mm}body{font-family:Arial,sans-serif;color:#111827}h1,h2{margin:0 0 12px}table{width:100%;border-collapse:collapse}th,td{border:1px solid #cbd5e1;padding:8px;text-align:left}th{background:#e2e8f0}</style></head><body>${html}</body></html>`);
	documentNode.close();

	frame.contentWindow.focus();
	frame.contentWindow.print();
	setTimeout(() => document.body.removeChild(frame), 1000);
};
